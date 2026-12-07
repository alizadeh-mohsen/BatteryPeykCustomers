using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using BatteryPeykCustomers.Model;
using BatteryPeykCustomers.Data;

namespace BatteryPeykCustomers.Pages.Admin.OldBatteries;

public class DeleteModel : PageModel
{
    private readonly ApplicationDbContext _context;

    public DeleteModel(ApplicationDbContext context)
    {
        _context = context;
    }

    [BindProperty]
    public OldBattery OldBattery { get; set; } = default!;

    public async Task<IActionResult> OnGetAsync(int? id)
    {
        if (id is null)
        {
            return NotFound();
        }

        var oldbattery = await _context.OldBattery.FirstOrDefaultAsync(m => m.Id == id);
        if (oldbattery is null)
        {
            return NotFound();
        }
        else
        {
            OldBattery = oldbattery;
        }

        return Page();
    }

    public async Task<IActionResult> OnPostAsync(int? id)
    {
        if (id is null)
        {
            return NotFound();
        }

        var oldbattery = await _context.OldBattery.FindAsync(id);
        if (oldbattery != null)
        {
            OldBattery = oldbattery;
            _context.OldBattery.Remove(OldBattery);
            await _context.SaveChangesAsync();
        }

        return RedirectToPage("./Index");
    }
}
