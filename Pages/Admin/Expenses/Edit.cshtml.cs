using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Mvc.Rendering;
using BatteryPeykCustomers.Model;
using BatteryPeykCustomers.Data;

namespace BatteryPeykCustomers.Pages.Admin.Expenses;

public class EditModel : PageModel
{
    private readonly ApplicationDbContext _context;

    public EditModel(ApplicationDbContext context)
    {
        _context = context;
    }

    [BindProperty]
    public Expense Expense { get; set; } = default!;

    public async Task<IActionResult> OnGetAsync(int? id)
    {
        if (id is null)
        {
            return NotFound();
        }

        var expense = await _context.Expense.FirstOrDefaultAsync(m => m.Id == id);
        if (expense is null)
        {
            return NotFound();
        }
        Expense = expense;
        await PopulateDropdownsAsync();
        return Page();
    }

    // To protect from overposting attacks, enable the specific properties you want to bind to.
    // For more details, see https://aka.ms/RazorPagesCRUD.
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

        Expense.Counterparty = counterparty!;
        Expense.Reason = reason!;
        _context.Attach(Expense).State = EntityState.Modified;

        try
        {
            await _context.SaveChangesAsync();
        }
        catch (DbUpdateConcurrencyException)
        {
            if (!ExpenseExists(Expense.Id))
            {
                return NotFound();
            }
            else
            {
                throw;
            }
        }

        return RedirectToPage("./Index");
    }

    private async Task PopulateDropdownsAsync()
    {
        var counterparties = await _context.Counterparty.OrderBy(c => c.Title).ToListAsync();
        var reasons = await _context.Reason.OrderBy(r => r.Title).ToListAsync();

        ViewData["CounterpartyId"] = new SelectList(counterparties, "Id", "Title", Expense?.CounterpartyId);
        ViewData["ReasonId"] = new SelectList(reasons, "Id", "Title", Expense?.ReasonId);
    }

    private bool ExpenseExists(int id)
    {
        return _context.Expense.Any(e => e.Id == id);
    }
}
