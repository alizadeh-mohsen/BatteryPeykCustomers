using BatteryPeykCustomers.Data;
using BatteryPeykCustomers.Model;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace BatteryPeykCustomers.Pages.Admin.TransactionPages;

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
    public Transaction Transaction { get; set; } = default!;

    // To protect from overposting attacks, see https://aka.ms/RazorPagesCRUD.
    public async Task<IActionResult> OnPostAsync()
    {
        if (!ModelState.IsValid)
        {
            return Page();
        }

        _context.Transaction.Add(Transaction);
        await _context.SaveChangesAsync();

        return RedirectToPage("./Index");
    }

    private async Task PopulateDropdownsAsync()
    {
        var branches = await _context.Branch.OrderBy(b => b.Name).ToListAsync();
        //var counterparties = await _context.Counterparty.OrderBy(c => c.Name).ToListAsync();
        //var reasons = await _context.Reason.OrderBy(r => r.Title).ToListAsync();
        var bankAccounts = await _context.BankAccount.OrderBy(b => b.Name).ToListAsync();

        ViewData["BranchId"] = new SelectList(branches, "Id", "Name", Transaction?.BranchId);
        //ViewData["CounterpartyId"] = new SelectList(counterparties, "Id", "Name", Transaction?.CounterpartyId);
        //ViewData["ReasonId"] = new SelectList(reasons, "Id", "Title", Transaction?.ReasonId);
        ViewData["BankAccountId"] = new SelectList(bankAccounts, "Id", "Name", Transaction?.BankAccountId);
    }
}
