using BatteryPeykCustomers.Data;
using BatteryPeykCustomers.Model;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace BatteryPeykCustomers.Pages.Admin.Expenses;

public class DeleteModel : PageModel
{
    private readonly ApplicationDbContext _context;

    public DeleteModel(ApplicationDbContext context)
    {
        _context = context;
    }

    [BindProperty]
    public Transaction Expense { get; set; } = default!;

    public async Task<IActionResult> OnGetAsync(int? id)
    {
        if (id is null)
        {
            return NotFound();
        }

        var expense = await _context.Transaction
            .Include(e => e.Branch)
            .FirstOrDefaultAsync(m => m.Id == id);
        if (expense is null)
        {
            return NotFound();
        }
        else
        {
            Expense = expense;
        }

        return Page();
    }

    public async Task<IActionResult> OnPostAsync(int? id)
    {
        if (id is null)
        {
            return NotFound();
        }

        var expense = await _context.Transaction.FindAsync(id);
        if (expense != null)
        {
            Expense = expense;
            _context.Transaction.Remove(Expense);
            await _context.SaveChangesAsync();
        }

        return RedirectToPage("./Index");
    }
}
