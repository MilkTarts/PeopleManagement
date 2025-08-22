using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using PeopleManagement.Data;
using PeopleManagement.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace PeopleManagement.Controllers
{
    [Authorize]
    public class TransactionsController : Controller
    {
        private readonly ApplicationDbContext _context;

        public TransactionsController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: Transactions
        public async Task<IActionResult> Index()
        {
            var applicationDbContext = _context.Transactions.Include(t => t.Account);
            return View(await applicationDbContext.ToListAsync());
        }

        // GET: Transactions/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var transaction = await _context.Transactions
                .Include(t => t.Account)
                .FirstOrDefaultAsync(m => m.Code == id);
            if (transaction == null)
            {
                return NotFound();
            }

            return View(transaction);
        }

        // GET: Transactions/Create
        public IActionResult Create(int accountCode)
        {
            //pass accountcode to view using viewdata
            var transaction = new Transaction
            {
                AccountCode = accountCode,
                TransactionDate = DateTime.Now // Set a default value for the date.
            };

            // pass this pre-filled model to the view.
            return View(transaction);
        }

        // POST: Transactions/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("AccountCode,TransactionDate,Amount,Description")] Transaction transaction)
        {
            
            //ignorethe Account navigation property is null.
            ModelState.Remove("Account");

            // get the account associated with the transaction.
            var account = await _context.Accounts.FirstOrDefaultAsync(a => a.Code == transaction.AccountCode);
            if (account == null)
            {
                return NotFound();
            }

            // Check if the account is open before allowing a new transaction.
            if (account.AccountStatus != "Open")
            {
                ModelState.AddModelError(string.Empty, "Cannot add transactions to a closed account.");
                return View(transaction);
            }

            
            if (ModelState.IsValid)
            {
                // Set the capture date to the current date and time.
                transaction.CaptureDate = DateTime.Now;

                _context.Add(transaction);

                account.OutstandingBalance += transaction.Amount;
                _context.Update(account);

                await _context.SaveChangesAsync();

                return RedirectToAction("Details", "Accounts", new { id = transaction.AccountCode });
            }

            return View(transaction);

        }

        // GET: Transactions/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var transaction = await _context.Transactions.FindAsync(id);
            if (transaction == null)
            {
                return NotFound();
            }
            ViewData["AccountCode"] = new SelectList(_context.Accounts, "Code", "AccountNumber", transaction.AccountCode);
            return View(transaction);
        }

        // POST: Transactions/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Code,AccountCode,TransactionDate,CaptureDate,Amount,Description")] Transaction transaction)
        {
            if (id != transaction.Code)
            {
                return NotFound();
            }

            // transaction cant be 0
            if (transaction.Amount == 0)
            {
                ModelState.AddModelError("Amount", "The transaction amount cannot be zero."); 
            }
            if (transaction.TransactionDate > DateTime.Now)
            {
                ModelState.AddModelError("TransactionDate", "The transaction date cannot be in the future."); 
            }

            
            ModelState.Remove("Account");

            if (ModelState.IsValid)
            {
                // get the original transaction from the database before any changes are made.
                // AsNoTracking() tells EF not to watch this object for changes.
                var originalTransaction = await _context.Transactions.AsNoTracking().FirstOrDefaultAsync(t => t.Code == transaction.Code);

                // Find the parent account.
                var account = await _context.Accounts.FindAsync(transaction.AccountCode);

                if (account == null || originalTransaction == null)
                {
                    return NotFound();
                }

                
                // Calculate the difference between the new amount and the old amount
                var amountDifference = transaction.Amount - originalTransaction.Amount;

                // change balance by the difference
                account.OutstandingBalance += amountDifference;

                try
                {
                    // update the transaction and the account in the database.
                    _context.Update(transaction);
                    _context.Update(account);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!_context.Transactions.Any(e => e.Code == transaction.Code))
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }
                // Redirect back to the account details page.
                return RedirectToAction("Details", "Accounts", new { id = transaction.AccountCode });
            }
            return View(transaction);
        }

        // GET: Transactions/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var transaction = await _context.Transactions
                .Include(t => t.Account)
                .FirstOrDefaultAsync(m => m.Code == id);
            if (transaction == null)
            {
                return NotFound();
            }

            return View(transaction);
        }

        // POST: Transactions/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            // Find the transaction that needs to be deleted.
            var transaction = await _context.Transactions.FindAsync(id);
            if (transaction == null)
            {
                return NotFound();
            }

            // Find the parent account.
            var account = await _context.Accounts.FindAsync(transaction.AccountCode);
            if (account == null)
            {
                
                return NotFound();
            }

            
            // Subtract the amount of the deleted transaction from the account balance
            account.OutstandingBalance -= transaction.Amount;

            // Remove the transaction from the database context.
            _context.Transactions.Remove(transaction);

            // Mark the account as updated.
            _context.Update(account);

            // Save both changes to the database.
            await _context.SaveChangesAsync();

            // Redirect back to the account details page.
            return RedirectToAction("Details", "Accounts", new { id = transaction.AccountCode });
        }

        private bool TransactionExists(int id)
        {
            return _context.Transactions.Any(e => e.Code == id);
        }
    }
}
