using BatteryPeykCustomers.Data;
using BatteryPeykCustomers.Model;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace BatteryPeykCustomers.Pages.Admin.Deliveries;

public class IndexModel : PageModel
{
    private readonly ApplicationDbContext _context;

    public IndexModel(ApplicationDbContext context)
    {
        _context = context;
    }

    public IList<Delivery> DeliveryList { get; set; } = default!;

    public async Task OnGetAsync()
    {
        var query = _context.Delivery.AsNoTracking()
            .Include(d => d.DeliveryStaff)
            .OrderByDescending(d => d.Date)
            .AsQueryable();

        var delivery = await query.ToListAsync();

        DeliveryList = delivery;
    }
}
