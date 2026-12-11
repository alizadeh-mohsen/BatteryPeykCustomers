using BatteryPeykCustomers.Data;
using BatteryPeykCustomers.Model;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace BatteryPeykCustomers.Pages.Admin.UsedBatteries;

public class IndexModel : PageModel
{
    private readonly ApplicationDbContext _context;

    public IndexModel(ApplicationDbContext context)
    {
        _context = context;
    }

    public IList<UsedBattery> UsedBattery { get; set; } = default!;

    public async Task OnGetAsync()
    {
        var query = _context.UsedBattery
            .Include(u => u.Branch)
            .AsNoTracking();
        UsedBattery = await query.ToListAsync();
    }
}
