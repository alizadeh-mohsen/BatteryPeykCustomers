using BatteryPeykCustomers.Data;
using BatteryPeykCustomers.Model;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace BatteryPeykCustomers.Pages.Admin.Profits
{
    public class CreateModel : PageModel
    {
        [BindProperty(SupportsGet = true)]
        public DateTime? Date { get; set; } = DateTime.Today;

        private readonly ApplicationDbContext _context;

        public CreateModel(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> OnGetAsync()
        {
            await PopulateDropdownsAsync();
            return Page();
        }

        [BindProperty]
        public Profit Profit { get; set; } = default!;

        // To protect from overposting attacks, see https://aka.ms/RazorPagesCRUD.
        public async Task<IActionResult> OnPostAsync()
        {
            //if (!ModelState.IsValid)
            //{
            //    await PopulateDropdownsAsync();
            //    return Page();
            //}

            //var branch = await _context.Branch.FindAsync((object)Expense.BranchId);
            //var counterparty = await _context.Counterparty.FindAsync((object)Expense.CounterpartyId);
            //var reason = await _context.Reason.FindAsync((object)Expense.ReasonId);
            //var bankAccount = await _context.BankAccount.FindAsync((object)Expense.BankAccountId);

            //if (branch is null)
            //{
            //    ModelState.AddModelError(nameof(Expense.BranchId), "شعبه معتبر انتخاب کنید.");
            //}

            //if (counterparty is null)
            //{
            //    ModelState.AddModelError(nameof(Expense.CounterpartyId), "طرف حساب معتبر انتخاب کنید.");
            //}

            //if (reason is null)
            //{
            //    ModelState.AddModelError(nameof(Expense.ReasonId), "دلیل معتبر انتخاب کنید.");
            //}

            if (!ModelState.IsValid)
            {
                await PopulateDropdownsAsync();
                return Page();
            }

            //Expense.Date = Date ?? DateTime.Today;
            //Expense.Branch = branch!;
            //Expense.Counterparty = counterparty!;
            //Expense.Reason = reason!;
            //Profit.TransactionType = Helpers.Enums.TransactionType.Deposit;


            _context.Profit.Add(Profit);
            await _context.SaveChangesAsync();

            return RedirectToPage("./Index");
        }

        private async Task PopulateDropdownsAsync()
        {
            var branches = await _context.Branch.OrderBy(b => b.Name).ToListAsync();
            //var counterparties = await _context.Counterparty.OrderBy(c => c.Name).ToListAsync();
            //var reasons = await _context.Reason.OrderBy(r => r.Title).ToListAsync();
            //var bankAccounts = await _context.BankAccount.OrderBy(b => b.Name).ToListAsync();

            ViewData["BranchId"] = new SelectList(branches, "Id", "Name", Profit?.BranchId);
            //ViewData["CounterpartyId"] = new SelectList(counterparties, "Id", "Name", Profit?.CounterpartyId);
            //ViewData["ReasonId"] = new SelectList(reasons, "Id", "Title", Profit?.ReasonId);
            //ViewData["BankAccountId"] = new SelectList(bankAccounts, "Id", "Name", Profit?.BankAccountId);
        }
    }
}
