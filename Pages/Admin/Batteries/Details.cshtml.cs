using BatteryPeykCustomers.Data;
using BatteryPeykCustomers.Model;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace BatteryPeykCustomers.Pages.Admin.Batteries;

public class DetailsModel : PageModel
{
    private readonly ApplicationDbContext _context;
    public DetailsModel(ApplicationDbContext context)
    {
        _context = context;
    }

    public Battery Battery { get; set; } = default!;

    public async Task<IActionResult> OnGetAsync(int? id)
    {
        if (id is null)
        {
            return NotFound();
        }

        var battery = await _context.Battery.Include(b => b.Amper)
            .Include(b => b.Brand).FirstOrDefaultAsync(m => m.Id == id);
        if (battery is null)
        {
            return NotFound();
        }
        else
        {
            Battery = battery;
        }

        return Page();
    }
}
