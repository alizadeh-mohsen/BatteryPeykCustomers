using BatteryPeykCustomers.Data;
using BatteryPeykCustomers.Helpers.Enums;
using BatteryPeykCustomers.Model;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;

namespace BatteryPeykCustomers.Pages.Admin.OldBatteries;

public class QuickMoveModel(ApplicationDbContext context) : PageModel
{
    [BindProperty]
    public int? SourceBranchId { get; set; }

    [BindProperty]
    public int? DestinationBranchId { get; set; }

    [BindProperty]
    [Required(ErrorMessage = "لطفاً دلیل جابجایی را انتخاب کنید.")]
    public MovementReason? MovementReason { get; set; }

    [BindProperty]
    public List<OldBatteryMovementInput> Items { get; set; } = [];

    public SelectList Branches { get; private set; } = default!;

    public async Task OnGetAsync()
    {
        await LoadPageAsync();
    }

    public async Task<IActionResult> OnGetStockAsync(int? sourceBranchId)
    {
        var items = sourceBranchId.HasValue && await context.Branch.AnyAsync(branch => branch.Id == sourceBranchId.Value)
            ? await context.OldBattery.AsNoTracking()
                .Where(stock => stock.BranchId == sourceBranchId.Value && stock.SellDate == null && stock.Quantity > 0)
                .OrderBy(stock => stock.BatteryCategory)
                .ThenBy(stock => stock.Quantity)
                .Select(stock => new OldBatteryMovementInput
                {
                    OldBatteryId = stock.Id,
                    BatteryCategory = stock.BatteryCategory,
                    AvailableAmperage = stock.Amperage,
                    AvailableQuantity = stock.Quantity,
                })
                .ToListAsync()
            : [];

        return new PartialViewResult
        {
            ViewName = "_QuickMoveItems",
            ViewData = new Microsoft.AspNetCore.Mvc.ViewFeatures.ViewDataDictionary<List<OldBatteryMovementInput>>(ViewData, items)
        };
    }

    public async Task<IActionResult> OnPostAsync()
    {
        await LoadPageAsync();

        var sourceBranchExists = SourceBranchId.HasValue &&
            await context.Branch.AnyAsync(branch => branch.Id == SourceBranchId.Value);
        if (!sourceBranchExists)
        {
            ModelState.AddModelError(nameof(SourceBranchId), "لطفاً شعبه مبدأ را انتخاب کنید.");
        }

        var destinationBranchExists = DestinationBranchId.HasValue &&
            await context.Branch.AnyAsync(branch => branch.Id == DestinationBranchId.Value);
        if (!destinationBranchExists)
        {
            ModelState.AddModelError(nameof(DestinationBranchId), "لطفاً شعبه مقصد را انتخاب کنید.");
        }
        else if (SourceBranchId == DestinationBranchId)
        {
            ModelState.AddModelError(nameof(DestinationBranchId), "شعبه مبدأ و مقصد باید متفاوت باشند.");
        }

        if (!MovementReason.HasValue || !Enum.IsDefined(MovementReason.Value))
        {
            ModelState.AddModelError(nameof(MovementReason), "دلیل جابجایی معتبر نیست.");
        }

        if (Items.Count == 0 || Items.Any(item => item.OldBatteryId <= 0 || !Enum.IsDefined(item.BatteryCategory)) ||
            Items.Select(item => item.OldBatteryId).Distinct().Count() != Items.Count)
        {
            ModelState.AddModelError(nameof(Items), "فهرست داغی‌های انتخاب‌شده معتبر نیست.");
        }

        if (!Items.Any(item => item.AmperageToMove > 0))
        {
            ModelState.AddModelError(nameof(Items), "آمپر حداقل یک نوع داغی را وارد کنید.");
        }

        if (!ModelState.IsValid)
        {
            return Page();
        }

        var selectedItems = Items.Where(item => item.AmperageToMove > 0).ToList();
        var oldBatteryIds = selectedItems.Select(item => item.OldBatteryId).ToArray();
        var sourceStock = await context.OldBattery
            .Where(stock => stock.BranchId == SourceBranchId!.Value && stock.SellDate == null &&
                oldBatteryIds.Contains(stock.Id))
            .ToDictionaryAsync(stock => stock.Id);

        foreach (var item in selectedItems)
        {
            if (!sourceStock.TryGetValue(item.OldBatteryId, out var stock) ||
                stock.BatteryCategory != item.BatteryCategory || stock.Amperage < item.AmperageToMove)
            {
                ModelState.AddModelError(nameof(Items), $"موجودی آمپراژ داغی «{item.BatteryCategory}» کافی نیست یا تغییر کرده است.");
            }
        }

        if (!ModelState.IsValid)
        {
            await LoadPageAsync();
            return Page();
        }

        var categories = selectedItems.Select(item => sourceStock[item.OldBatteryId].BatteryCategory).Distinct().ToArray();
        var destinationStock = await context.OldBattery
            .Where(stock => stock.BranchId == DestinationBranchId!.Value && categories.Contains(stock.BatteryCategory))
            .ToDictionaryAsync(stock => stock.BatteryCategory);

        foreach (var item in selectedItems)
        {
            var fromBranch = sourceStock[item.OldBatteryId];
            fromBranch.BranchId = DestinationBranchId ?? 0;

            //if (destinationStock.TryGetValue(item.BatteryCategory, out var toBranch))
            //{
            //    toBranch.Amperage = checked(toBranch.Amperage + item.AmperageToMove);
            //    toBranch.SellDate = null;
            //}
            //else
            //{
            //    toBranch = new OldBattery
            //    {
            //        BranchId = DestinationBranchId!.Value,
            //        BatteryCategory = item.BatteryCategory,
            //        Amperage = item.AmperageToMove
            //    };
            //    context.OldBattery.Add(toBranch);
            //    destinationStock.Add(item.BatteryCategory, toBranch);
            //}

            context.WarehouseMovement.Add(new WarehouseMovement
            {
                Date = DateTime.Now,
                SourceBranchId = SourceBranchId.Value,
                DestinationBranchId = DestinationBranchId.Value,
                BatteryCategory = item.BatteryCategory,
                Quantity = item.AmperageToMove,
                Amperage = item.AmperageToMove,
                MovementType = MovementType.Transfer,
                Source = MovementSourceOrDestination.Branch,
                Destination = MovementSourceOrDestination.Branch,
                MovementReason = MovementReason.Value,
                BatteryType = BatteryType.Old,
                Battery = item.BatteryCategory.GetDisplayName(),
                Description = "انتقال سریع داغی بین شعب"
            });
        }

        await context.SaveChangesAsync();
        TempData["success"] = "داغی‌های انتخاب‌شده با موفقیت بین شعب منتقل شدند.";
        return RedirectToPage("./Index");
    }

    private async Task LoadPageAsync()
    {
        Branches = new SelectList(
            await context.Branch.AsNoTracking().OrderBy(branch => branch.Name).ToListAsync(),
            "Id",
            "Name");

        if (SourceBranchId.HasValue && Items.Count > 0)
        {
            var oldBatteryIds = Items.Select(item => item.OldBatteryId).Distinct().ToArray();
            var availableStock = await context.OldBattery.AsNoTracking()
                .Where(stock => stock.BranchId == SourceBranchId.Value && stock.SellDate == null &&
                    oldBatteryIds.Contains(stock.Id))
                .ToDictionaryAsync(stock => stock.Id, stock => stock.Amperage);

            foreach (var item in Items)
            {
                item.AvailableAmperage = availableStock.GetValueOrDefault(item.OldBatteryId);
            }
        }
    }
}

public class OldBatteryMovementInput
{
    public int OldBatteryId { get; set; }

    public BatteryCategory BatteryCategory { get; set; }

    [Range(0, int.MaxValue, ErrorMessage = "آمپراژ نمی‌تواند منفی باشد.")]
    public int AmperageToMove { get; set; }

    public int AvailableAmperage { get; set; }
    public int AvailableQuantity { get; set; }
}
