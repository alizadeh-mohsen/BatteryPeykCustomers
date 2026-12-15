using BatteryPeykCustomers.Data;
using BatteryPeykCustomers.Helpers;
using BatteryPeykCustomers.Helpers.Enums;
using BatteryPeykCustomers.Model;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace BatteryPeykCustomers.Pages.Admin.OldBatteries;

public class IndexModel(ApplicationDbContext context, IPaginationService<OldBattery> paginationService) : PaginationModel

{
    [BindProperty]
    public Dictionary<string, int> Summary { get; set; } = new Dictionary<string, int>();

    [BindProperty(SupportsGet = true)]
    public int? SearchBranchId { get; set; }

    [BindProperty(SupportsGet = true)]
    public BatteryCategory? SearchBatteryType { get; set; }

    public SelectList BranchOptions { get; private set; } = null!;


    public IList<OldBattery> OldBattery { get; set; } = default!;

    public async Task OnGetAsync()
    {
        var branches = await context.Branch.AsNoTracking()
            .OrderBy(branch => branch.Name)
            .ToListAsync();
        BranchOptions = new SelectList(branches, "Id", "Name", SearchBranchId);

        var query = context.OldBattery.AsNoTracking()
            .Include(o => o.Branch)
             .OrderBy(o => o.BranchId).ThenBy(o => o.Amperage)
            .AsQueryable();

        if (SearchBranchId.HasValue)
        {
            query = query.Where(o => o.BranchId == SearchBranchId.Value);
        }
        if (SearchBatteryType.HasValue)
        {
            query = query.Where(o => o.BatteryCategory == SearchBatteryType.Value);
        }

        OldBattery = await paginationService.GetPaginatedResult(query, CurrentPage, PageSize);



        //foreach (var item in OldBattery)
        //{
        //    if (Summary.ContainsKey(item.Branch.Name))
        //    {
        //        Summary[item.Branch.Name] += item.Amperage;
        //    }
        //    else
        //    {
        //        Summary[item.Branch.Name] = item.Amperage;
        //    }
        //}


    }
}
