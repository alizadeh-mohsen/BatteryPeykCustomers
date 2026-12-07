using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using BatteryPeykCustomers.Model;
using BatteryPeykCustomers.Data;

namespace BatteryPeykCustomers.Pages.Admin.UsedBatteries;

public class DetailsModel : PageModel
{
    private readonly ApplicationDbContext _context;
    public DetailsModel(ApplicationDbContext context)
    {
        _context = context;
    }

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
}
