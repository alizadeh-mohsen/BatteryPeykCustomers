using BatteryPeykCustomers.Data;
using BatteryPeykCustomers.Model;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace BatteryPeykCustomers.Pages.Admin.Movements;

public class IndexModel : PageModel
{
    private readonly ApplicationDbContext _context;

    public IndexModel(ApplicationDbContext context)
    {
        _context = context;
    }

    public IList<WarehouseMovement> WarehouseMovement { get; set; } = default!;

    public async Task OnGetAsync()
    {
        var query = _context.WarehouseMovement.AsNoTracking()
            .Include(w => w.SourceBranch)
            .OrderByDescending(w => w.Date)
            .AsQueryable();
        WarehouseMovement = await query.ToListAsync();
    }
}
