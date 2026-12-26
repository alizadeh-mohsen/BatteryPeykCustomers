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
    [BindProperty(SupportsGet = true)]
    public int? SearchBranchId { get; set; }

    [BindProperty(SupportsGet = true)]
    public BatteryCategory? SearchBatteryType { get; set; }

    public SelectList BranchOptions { get; private set; } = null!;


    public IList<OldBattery> OldBattery { get; set; } = default!;
    public IList<BranchAmperageTotal> BranchAmperageTotals { get; private set; } = [];
    public int TotalAmperage { get; private set; }
    public int TotalCount { get; private set; }

    public async Task<IActionResult> OnPostSetMissingSellDatesAsync()
    {
        var updatedCount = await context.OldBattery
            .Where(battery => battery.SellDate == null)
            .ExecuteUpdateAsync(updates => updates.SetProperty(battery => battery.SellDate, (DateTime?)DateTime.Today));

        TempData["success"] = updatedCount == 0
            ? "تاریخ فروشی برای تکمیل وجود نداشت."
            : $"تاریخ فروش امروز برای {updatedCount} مورد ثبت شد.";

        return RedirectToPage("./Index", new { SearchBranchId, SearchBatteryType });
    }

    public async Task OnGetAsync()
    {
        var branches = context.Branch.AsNoTracking()
            .OrderBy(branch => branch.Name);

        BranchOptions = new SelectList(await branches.ToListAsync(), "Id", "Name", SearchBranchId);

        var amperageTotalsQuery = context.OldBattery
            .Where(b => b.SellDate == null)
            .Include(battery => battery.Branch)
            .AsNoTracking()
            .AsQueryable();

        if (SearchBranchId.HasValue)
        {
            amperageTotalsQuery = amperageTotalsQuery.Where(battery => battery.BranchId == SearchBranchId.Value);
        }

        BranchAmperageTotals = await amperageTotalsQuery
            .GroupBy(battery => battery.Branch!.Name)
            .Select(group => new BranchAmperageTotal(
                group.Key,
                group.Sum(battery => battery.Amperage),
                group.Sum(battery => battery.Quantity)))
            .ToListAsync();


        var query = context.OldBattery.AsNoTracking()
            .Where(b => b.SellDate == null && b.Amperage > 0)
            .Include(o => o.Branch)
             .OrderBy(o => o.BranchId).ThenBy(o => o.Amperage)
            .AsQueryable();


        TotalAmperage = query.Sum(c => c.Amperage);
        TotalCount = query.Sum(c => c.Quantity);

        if (SearchBranchId.HasValue)
        {
            query = query.Where(o => o.BranchId == SearchBranchId.Value);
        }
        if (SearchBatteryType.HasValue)
        {
            query = query.Where(o => o.BatteryCategory == SearchBatteryType.Value);
        }

        Count = await paginationService.GetCount(query);
        OldBattery = await paginationService.GetPaginatedResult(query, CurrentPage, PageSize);
    }
}

public sealed record BranchAmperageTotal(string BranchName, int TotalAmperage, int TotalQuantity);
