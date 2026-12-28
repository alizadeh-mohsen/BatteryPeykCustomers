using BatteryPeykCustomers.Data;
using BatteryPeykCustomers.Helpers;
using BatteryPeykCustomers.Helpers.Enums;
using BatteryPeykCustomers.Model;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace BatteryPeykCustomers.Pages.Admin.OrderDetails;

public class IndexModel(ApplicationDbContext context) : PaginationModel
{
    [BindProperty]
    public string CustomerName { get; set; }

    [BindProperty]
    public string CustomerId { get; set; }

    [BindProperty(SupportsGet = true)]
    public string? PurchaseDateFrom { get; set; }

    [BindProperty(SupportsGet = true)]
    public string? PurchaseDateTo { get; set; }

    [BindProperty(SupportsGet = true)]
    public string? DepartmentFilter { get; set; }

    [BindProperty(SupportsGet = true)]
    public string? PlateFilter { get; set; }

    public bool IsCompany { get; set; }

    public IList<Order> Order { get; set; } = default!;

    public async Task OnGetAsync(int? customerId)
    {
        CustomerId = customerId?.ToString();
        var customer = customerId.HasValue
            ? await context.Customer.AsNoTracking().FirstOrDefaultAsync(c => c.Id == customerId.Value)
            : null;
        CustomerName = customer?.Name;
        IsCompany = customer?.CustomerType == CustomerType.Company;

        var query = context.Order.AsNoTracking()
            .Include(o => o.Customer)
            .Include(o => o.DeliveryStaff)
            .Include(o => o.Vehicle)
            .Include(o => o.NewBattery).ThenInclude(b => b.Battery)
            .Where(o => o.CustomerId == customerId);

        if (!string.IsNullOrWhiteSpace(PurchaseDateFrom))
        {
            query = query.Where(o => o.PurchaseDate >= PurchaseDateFrom.ToGregorainDate());
        }

        if (!string.IsNullOrWhiteSpace(PurchaseDateTo))
        {
            var toDate = PurchaseDateTo.ToGregorainDate().AddDays(1);
            query = query.Where(o => o.PurchaseDate < toDate);
        }

        if (IsCompany)
        {
            if (!string.IsNullOrWhiteSpace(DepartmentFilter))
            {
                var department = DepartmentFilter.Trim();
                query = query.Where(o => o.Department != null && o.Department.Contains(department));
            }

            if (!string.IsNullOrWhiteSpace(PlateFilter))
            {
                var plate = PlateFilter.Trim();
                query = query.Where(o => o.Plate != null && o.Plate.Contains(plate));
            }
        }

        Order = await query.ToListAsync();
    }
}
