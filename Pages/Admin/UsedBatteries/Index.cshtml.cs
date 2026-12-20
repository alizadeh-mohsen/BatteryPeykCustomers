using BatteryPeykCustomers.Data;
using BatteryPeykCustomers.Helpers;
using BatteryPeykCustomers.Model;
using Microsoft.EntityFrameworkCore;

namespace BatteryPeykCustomers.Pages.Admin.UsedBatteries;

public class IndexModel(ApplicationDbContext context, IPaginationService<UsedBattery> paginationService) : PaginationModel

{
    public IList<UsedBattery> UsedBattery { get; set; } = default!;

    public async Task OnGetAsync()
    {
        var query = context.UsedBattery
            .Where(c => c.Quantity > 0)
            .Include(u => u.Branch)
            .AsNoTracking().AsQueryable();

        Count = await paginationService.GetCount(query);
        UsedBattery = await paginationService.GetPaginatedResult(query, CurrentPage, PageSize);
    }
}
