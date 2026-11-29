using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using BatteryPeykCustomers.Model;
using BatteryPeykCustomers.Data;

namespace BatteryPeykCustomers.Pages.Admin.Branches;

public class DeleteModel : PageModel
{
    private readonly ApplicationDbContext _context;

    public DeleteModel(ApplicationDbContext context)
    {
        _context = context;
    }

    [BindProperty]
    public Branch Branch { get; set; } = default!;

    public async Task<IActionResult> OnGetAsync(int? id)
    {
        if (id is null)
        {
            return NotFound();
        }

        var branch = await _context.Branch.FirstOrDefaultAsync(m => m.Id == id);
        if (branch is null)
        {
            return NotFound();
        }
        else
        {
            Branch = branch;
        }

        return Page();
    }

    public async Task<IActionResult> OnPostAsync(int? id)
    {
        if (id is null)
        {
            return NotFound();
        }

        var branch = await _context.Branch.FindAsync(id);
        if (branch != null)
        {
            Branch = branch;
            _context.Branch.Remove(Branch);
            await _context.SaveChangesAsync();
        }

        return RedirectToPage("./Index");
    }
}
