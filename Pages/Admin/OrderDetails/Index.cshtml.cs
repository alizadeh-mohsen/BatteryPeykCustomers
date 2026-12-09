using BatteryPeykCustomers.Data;
using BatteryPeykCustomers.Model;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace BatteryPeykCustomers.Pages.Admin.OrderDetails;

public class IndexModel : PageModel
{
    [BindProperty]
    public string CustomerName { get; set; }

    [BindProperty]
    public string CustomerId { get; set; }


    private readonly ApplicationDbContext _context;

    public IndexModel(ApplicationDbContext context)
    {
        _context = context;
    }

    public IList<Order> Order { get; set; } = default!;

    public async Task OnGetAsync(int? customerId)
    {
        var query = _context.Order.AsNoTracking()
            .Include(o => o.Customer)
            .Include(o => o.DeliveryStaff)
            .Include(o => o.Vehicle)
            .Include(o => o.Battery)
            .ThenInclude(b => b.Battery).Where(o => o.CustomerId == customerId);
        Order = await query.ToListAsync();

        CustomerId = Order.FirstOrDefault()?.CustomerId.ToString();
        CustomerName = Order.FirstOrDefault()?.Customer?.Name;
    }
}
