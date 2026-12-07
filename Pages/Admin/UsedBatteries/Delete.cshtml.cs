using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using BatteryPeykCustomers.Model;
using BatteryPeykCustomers.Data;

namespace BatteryPeykCustomers.Pages.Admin.UsedBatteries;

public class DeleteModel : PageModel
{
    private readonly ApplicationDbContext _context;

    public DeleteModel(ApplicationDbContext context)
    {
        _context = context;
    }

    [BindProperty]
    public UsedBattery UsedBattery { get; set; } = default!;

    public async Task<IActionResult> OnGetAsync(int? id)
    {
        if (id is null)
        {
            return NotFound();
        }

        var usedbattery = await _context.UsedBattery.FirstOrDefaultAsync(m => m.Id == id);
        if (usedbattery is null)
        {
            return NotFound();
        }
        else
        {
            UsedBattery = usedbattery;
        }

        return Page();
    }

    public async Task<IActionResult> OnPostAsync(int? id)
    {
        if (id is null)
        {
            return NotFound();
        }

        var usedbattery = await _context.UsedBattery.FindAsync(id);
        if (usedbattery != null)
        {
            UsedBattery = usedbattery;
            _context.UsedBattery.Remove(UsedBattery);
            await _context.SaveChangesAsync();
        }

        return RedirectToPage("./Index");
    }
}
