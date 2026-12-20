using BatteryPeykCustomers.Data;
using BatteryPeykCustomers.Helpers;
using BatteryPeykCustomers.Model;
using Microsoft.EntityFrameworkCore;

namespace BatteryPeykCustomers.Pages.Admin.WarrantyBatteries;

public class IndexModel(ApplicationDbContext context, IPaginationService<WarrantyBattery> customerService) : PaginationModel

{
    public IList<WarrantyBattery> WarrantyBattery { get; set; } = default!;

    public async Task OnGetAsync()
    {
        var query = context.WarrantyBattery
            .Where(w => w.Quantity > 0)
            .Include(w => w.Branch)
            .Include(w => w.Battery)
            .AsNoTracking()
            .AsQueryable();

        WarrantyBattery = await customerService.GetPaginatedResult(query, CurrentPage, PageSize);
    }
}
