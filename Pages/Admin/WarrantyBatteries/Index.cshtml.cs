using BatteryPeykCustomers.Data;
using BatteryPeykCustomers.Model;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace BatteryPeykCustomers.Pages.Admin.WarrantyBatteries;

public class IndexModel : PageModel
{
    private readonly ApplicationDbContext _context;

    public IndexModel(ApplicationDbContext context)
    {
        _context = context;
    }

    public IList<WarrantyBattery> WarrantyBattery { get; set; } = default!;

    public async Task OnGetAsync()
    {
        var query = _context.WarrantyBattery.AsNoTracking()
            .Include(w => w.Branch)
            .Include(w => w.Battery)
            .AsQueryable();
        WarrantyBattery = await query.ToListAsync();
    }
}
