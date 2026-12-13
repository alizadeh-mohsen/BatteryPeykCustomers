using BatteryPeykCustomers.Data;
using BatteryPeykCustomers.Model.ViewModels;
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

    public IList<DeliveryViewModel> Delivery { get; set; } = default!;

    public async Task OnGetAsync()
    {
        var query = _context.Delivery.AsNoTracking()
            .Include(d => d.DeliveryStaff)
            .OrderByDescending(d => d.Date)
            .AsQueryable();



        var delivery = new DeliveryViewModel
        {
            Id = query.Select(d => d.Id).FirstOrDefault(),
            Date = query.Select(d => d.Date).FirstOrDefault(),
            DeliveryStaffId = query.Select(d => d.DeliveryStaffId).FirstOrDefault(),
            DeliveryStaff = query.Select(d => d.DeliveryStaff).FirstOrDefault(),
            Overtime = query.Select(d => d.Overtime).FirstOrDefault()
        };


        Delivery = delivery;
    }
}
