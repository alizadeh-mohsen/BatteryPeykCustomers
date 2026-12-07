using BatteryPeykCustomers.Data;
using BatteryPeykCustomers.Model;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace BatteryPeykCustomers.Pages.Admin.WarrantyBatteries;

public class DetailsModel : PageModel
{
    private readonly ApplicationDbContext _context;
    public DetailsModel(ApplicationDbContext context)
    {
        _context = context;
    }

    public WarrantyBattery WarrantyBattery { get; set; } = default!;

    public async Task<IActionResult> OnGetAsync(int? id)
    {
        if (id is null)
        {
            return NotFound();
        }

        var warrantybattery = await _context.WarrantyBattery.FirstOrDefaultAsync(m => m.Id == id);
        if (warrantybattery is null)
        {
            return NotFound();
        }
        else
        {
            WarrantyBattery = warrantybattery;
        }

        return Page();
    }
}
