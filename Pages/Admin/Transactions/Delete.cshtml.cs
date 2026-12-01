using BatteryPeykCustomers.Data;
using BatteryPeykCustomers.Model;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace BatteryPeykCustomers.Pages.Admin.TransactionPages;

public class DeleteModel : PageModel
{
    private readonly ApplicationDbContext _context;

    public DeleteModel(ApplicationDbContext context)
    {
        _context = context;
    }

    [BindProperty]
    public Transaction Transaction { get; set; } = default!;

    public async Task<IActionResult> OnGetAsync(int? id)
    {
        if (id is null)
        {
            return NotFound();
        }

        var transaction = await _context.Transaction.FirstOrDefaultAsync(m => m.Id == id);
        if (transaction is null)
        {
            return NotFound();
        }
        else
        {
            Transaction = transaction;
        }

        return Page();
    }

    public async Task<IActionResult> OnPostAsync(int? id)
    {
        if (id is null)
        {
            return NotFound();
        }

        var transaction = await _context.Transaction.FindAsync(id);
        if (transaction != null)
        {
            Transaction = transaction;
            _context.Transaction.Remove(Transaction);
            await _context.SaveChangesAsync();
        }

        return RedirectToPage("./Index");
    }
}
