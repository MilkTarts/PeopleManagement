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
    public class AccountsController : Controller
    {
        private readonly ApplicationDbContext _context;

        public AccountsController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: Accounts
        public async Task<IActionResult> Index()
        {
            var applicationDbContext = _context.Accounts.Include(a => a.Person);
            return View(await applicationDbContext.ToListAsync());
        }

        // GET: Accounts/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var account = await _context.Accounts
                .Include(a => a.Person)// who the account belongs to
                .Include(a => a.Transactions) // this loads transactions
                .FirstOrDefaultAsync(m => m.Code == id);
            if (account == null)
            {
                return NotFound();
            }

            return View(account);
        }

        // GET: Accounts/Create
        public IActionResult Create(int personCode)
        {
            ViewData["PersonCode"] = personCode;
            return View();
        }

        // POST: Accounts/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("PersonCode,AccountNumber")] Account account)
        {
            // Set default values for a new account
            account.OutstandingBalance = 0;
            account.AccountStatus = "Open"; //add this property to the DB first.


            _context.Add(account);
            await _context.SaveChangesAsync();

            // Redirect back to the details page for the person
            return RedirectToAction("Details", "Persons", new { id = account.PersonCode });
            //ViewData["PersonCode"] = new SelectList(_context.Persons, "Code", "IdNumber", account.PersonCode);
            //return View(account);
        }

        // GET: Accounts/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var account = await _context.Accounts.FindAsync(id);
            if (account == null)
            {
                return NotFound();
            }
            ViewData["PersonCode"] = new SelectList(_context.Persons, "Code", "IdNumber", account.PersonCode);
            return View(account);
        }

        // POST: Accounts/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Code,PersonCode,AccountNumber,AccountStatus,OutstandingBalance")] Account account)
        {
            if (id != account.Code)
            {
                return NotFound();
            }

            // Explicitly remove potential errors for navigation properties.
            ModelState.Remove("Person");
            ModelState.Remove("Transactions");

            if (ModelState.IsValid)
            {
                try
                {
                    //get the original account from the DB...
                    var accountToUpdate = await _context.Accounts.FindAsync(id);
                    if (accountToUpdate == null)
                    {
                        return NotFound();
                    }

                    // update the properties we want the user to be able to change.
                    accountToUpdate.AccountNumber = account.AccountNumber;
                    accountToUpdate.AccountStatus = account.AccountStatus;

                    // The OutstandingBalance is not updated from the form. It is only changed by transactions.

                    _context.Update(accountToUpdate);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!_context.Accounts.Any(e => e.Code == account.Code))
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }
                // Redirect back to the details page for the PERSON who owns the account.
                return RedirectToAction("Details", "Persons", new { id = account.PersonCode });
            }
            return View(account);
        }

        // GET: Accounts/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var account = await _context.Accounts
                .Include(a => a.Person)
                .FirstOrDefaultAsync(m => m.Code == id);
            if (account == null)
            {
                return NotFound();
            }

            return View(account);
        }

        // POST: Accounts/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            // Load the account and its transactions
            var account = await _context.Accounts
                .Include(a => a.Transactions)
                .FirstOrDefaultAsync(a => a.Code == id);

            if (account == null)
            {
                return NotFound();
            }

            // Do not allow deletion if the account balance is not zero.
            if (account.OutstandingBalance != 0)
            {
                ModelState.AddModelError(string.Empty, "This account cannot be deleted because its outstanding balance is not zero.");
                return View("Delete", account);
            }

            // If checks pass, delete the transactions first.
            if (account.Transactions.Any())
            {
                _context.Transactions.RemoveRange(account.Transactions);
            }

            // Then, delete the account itself.
            _context.Accounts.Remove(account);
            await _context.SaveChangesAsync();

            // Redirect back to the person's detail page.
            return RedirectToAction("Details", "Persons", new { id = account.PersonCode });
        }

        private bool AccountExists(int id)
        {
            return _context.Accounts.Any(e => e.Code == id);
        }
    }
}
