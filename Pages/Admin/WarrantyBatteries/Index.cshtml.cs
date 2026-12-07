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
        WarrantyBattery = await _context.WarrantyBattery.ToListAsync();
    }
}
