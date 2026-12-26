using BatteryPeykCustomers.Data;
using BatteryPeykCustomers.Helpers.Enums;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace BatteryPeykCustomers.Pages.Admin.OldBatteries
{
    public class ResetModel(ApplicationDbContext context) : PageModel
    {
        [BindProperty(SupportsGet = true)]
        public int? SearchBranchId { get; set; }

        public SelectList BranchOptions { get; private set; } = null!;
        public Dictionary<BatteryCategory, (int Count, int TotalAmperage)> BatteryCategoryTotals { get; private set; } = [];

        public async Task<IActionResult> OnPostSellCategoryAsync(BatteryCategory? batteryCategory)
        {
            if (!batteryCategory.HasValue || !Enum.IsDefined(batteryCategory.Value))
            {
                TempData["error"] = "نوع باتری نامعتبر است.";
                return RedirectToPage("./Reset", new { SearchBranchId });
            }

            var query = context.OldBattery
                .Where(battery => battery.SellDate == null && battery.BatteryCategory == batteryCategory.Value);

            if (SearchBranchId.HasValue)
            {
                query = query.Where(battery => battery.BranchId == SearchBranchId.Value);
            }

            var updatedCount = await query.ExecuteUpdateAsync(updates =>
                updates.SetProperty(battery => battery.SellDate, (DateTime?)DateTime.Now));

            TempData["success"] = updatedCount == 0
                ? "داغی فروخته‌نشده‌ای برای این نوع باتری وجود نداشت."
                : $"تاریخ فروش امروز برای {updatedCount} مورد ثبت شد.";

            return RedirectToPage("./Reset", new { SearchBranchId });
        }

        public async Task OnGetAsync()
        {
            var branches = context.Branch.AsNoTracking()
                .OrderBy(branch => branch.Name);
            BranchOptions = new SelectList(await branches.ToListAsync(), "Id", "Name", SearchBranchId);

            var query = context.OldBattery
                .Where(battery => battery.SellDate == null)
                .AsNoTracking();

            if (SearchBranchId.HasValue)
            {
                query = query.Where(battery => battery.BranchId == SearchBranchId.Value);
            }

            var categoryTotals = await query
                .GroupBy(battery => battery.BatteryCategory)
                .Select(group => new
                {
                    BatteryCategory = group.Key,
                    Count = group.Sum(battery => battery.Quantity),
                    TotalAmperage = group.Sum(battery => battery.Amperage)
                })
                .ToDictionaryAsync(
                    group => group.BatteryCategory,
                    group => (group.Count, group.TotalAmperage));

            BatteryCategoryTotals = Enum.GetValues<BatteryCategory>()
                .ToDictionary(category => category, category => categoryTotals.GetValueOrDefault(category));
        }
    }
}
