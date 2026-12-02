using BatteryPeykCustomers.Data;
using BatteryPeykCustomers.Model;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace BatteryPeykCustomers.Pages.Admin.Batteries;

public class IndexModel : PageModel
{
    private readonly ApplicationDbContext _context;

    public IndexModel(ApplicationDbContext context)
    {
        _context = context;
    }

    public IList<Battery> Battery { get; set; } = default!;

    public async Task OnGetAsync()
    {
        Battery = await _context.Battery
            .Include(b => b.Amper)
            .Include(b => b.Brand)
            .ToListAsync();
    }
}
