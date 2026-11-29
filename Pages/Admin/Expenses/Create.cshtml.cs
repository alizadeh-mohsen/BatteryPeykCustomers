using BatteryPeykCustomers.Data;
using BatteryPeykCustomers.Model;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace BatteryPeykCustomers.Pages.Admin.Expenses;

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
    public Expense Expense { get; set; } = default!;

    // To protect from overposting attacks, see https://aka.ms/RazorPagesCRUD.
    public async Task<IActionResult> OnPostAsync()
    {
        if (!ModelState.IsValid)
        {
            await PopulateDropdownsAsync();
            return Page();
        }

        var counterparty = await _context.Counterparty.FindAsync(Expense.CounterpartyId);
        var reason = await _context.Reason.FindAsync(Expense.ReasonId);

        if (counterparty is null)
        {
            ModelState.AddModelError(nameof(Expense.CounterpartyId), "طرف حساب معتبر انتخاب کنید.");
        }

        if (reason is null)
        {
            ModelState.AddModelError(nameof(Expense.ReasonId), "دلیل معتبر انتخاب کنید.");
        }

        if (!ModelState.IsValid)
        {
            await PopulateDropdownsAsync();
            return Page();
        }

        Expense.Date = Date ?? DateTime.Today;
        Expense.Counterparty = counterparty!;
        Expense.Reason = reason!;

        _context.Expense.Add(Expense);
        await _context.SaveChangesAsync();

        return RedirectToPage("./Index");
    }

    private async Task PopulateDropdownsAsync()
    {
        var counterparties = await _context.Counterparty.OrderBy(c => c.Title).ToListAsync();
        var reasons = await _context.Reason.OrderBy(r => r.Title).ToListAsync();

        ViewData["CounterpartyId"] = new SelectList(counterparties, "Id", "Title", Expense?.CounterpartyId);
        ViewData["ReasonId"] = new SelectList(reasons, "Id", "Title", Expense?.ReasonId);
    }
}
