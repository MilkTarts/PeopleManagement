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
    [Authorize] //so only login users can access pages
    public class PersonsController : Controller
    {
        private readonly ApplicationDbContext _context;

        public PersonsController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: Persons
        public async Task<IActionResult> Index(string searchByIdNumber, string searchBySurname, string searchByAccountNumber)
        {
            // This is so we can display them back in the search boxes after the form is submitted.
            ViewData["CurrentIdNumberFilter"] = searchByIdNumber;
            ViewData["CurrentSurnameFilter"] = searchBySurname;
            ViewData["CurrentAccountNumberFilter"] = searchByAccountNumber;

            // Start with a query that includes all persons.
            // We use AsQueryable() to allow us to build the query step-by-step.
            var persons = from p in _context.Persons select p;

            // If a search term for ID Number is provided, filter the results.
            if (!String.IsNullOrEmpty(searchByIdNumber))
            {
                persons = persons.Where(p => p.IdNumber.Contains(searchByIdNumber));
            }

            // If a search term for Surname is provided, filter the results.
            if (!String.IsNullOrEmpty(searchBySurname))
            {
                persons = persons.Where(p => p.Surname.Contains(searchBySurname));
            }

            // If a search term for Account Number is provided, filter the results.
            // This is more complex because we need to look at the related Accounts table.
            if (!String.IsNullOrEmpty(searchByAccountNumber))
            {
                // We select persons where ANY of their accounts have an AccountNumber that contains the search term.
                persons = persons.Where(p => p.Accounts.Any(a => a.AccountNumber.Contains(searchByAccountNumber)));
            }

            // Execute the query and send the final list to the view.
            return View(await persons.AsNoTracking().ToListAsync());
        }

        // GET: Persons/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            // Use .Include() to tell EF Core to load the related Accountsfor this Person at the same time.
            var person = await _context.Persons
                .Include(p => p.Accounts)
                .FirstOrDefaultAsync(m => m.Code == id);
            if (person == null)
            {
                return NotFound();
            }

            return View(person);
        }

        // GET: Persons/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: Persons/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Code,Name,Surname,IdNumber")] Person person)
        {
            if (ModelState.IsValid)
            {
                _context.Add(person);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(person);
        }

        // GET: Persons/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var person = await _context.Persons.FindAsync(id);
            if (person == null)
            {
                return NotFound();
            }
            return View(person);
        }

        // POST: Persons/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Code,Name,Surname,IdNumber")] Person person)
        {
            if (id != person.Code)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(person);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!PersonExists(person.Code))
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }
                return RedirectToAction(nameof(Index));
            }
            return View(person);
        }

        // GET: Persons/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var person = await _context.Persons
                .FirstOrDefaultAsync(m => m.Code == id);
            if (person == null)
            {
                return NotFound();
            }

            return View(person);
        }

        // POST: Persons/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            // Load the person, their accounts and transactions for each account
            var person = await _context.Persons
                .Include(p => p.Accounts)
                    .ThenInclude(a => a.Transactions) // loads the transactions
                .FirstOrDefaultAsync(p => p.Code == id);

            if (person == null)
            {
                return NotFound();
            }

            if (person.Accounts.Any(a => a.AccountStatus == "Open"))
            {
                ModelState.AddModelError(string.Empty, "This person cannot be deleted because they still have one or more 'Open' accounts. Please close all accounts before deleting.");
                return View("Delete", person);
            }

            // if check passes gather all transactions from all accounts
            var transactionsToDelete = person.Accounts.SelectMany(a => a.Transactions);

            // Delete the records in the correct order 
            if (transactionsToDelete.Any())
            {
                _context.Transactions.RemoveRange(transactionsToDelete);
            }
            if (person.Accounts.Any())
            {
                _context.Accounts.RemoveRange(person.Accounts);
            }
            _context.Persons.Remove(person);

            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }

        private bool PersonExists(int id)
        {
            return _context.Persons.Any(e => e.Code == id);
        }
    }
}
