using BatteryPeykCustomers.Data;
using BatteryPeykCustomers.Helpers.Enums;
using BatteryPeykCustomers.Model;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;

namespace BatteryPeykCustomers.Pages.Admin.UsedBatteries;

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
    public List<UsedBatteryMovementInput> Items { get; set; } = [];

    public SelectList Branches { get; private set; } = default!;

    public async Task OnGetAsync() => await LoadPageAsync();

    public async Task<IActionResult> OnGetStockAsync(int? sourceBranchId)
    {
        var items = sourceBranchId.HasValue && await context.Branch.AnyAsync(branch => branch.Id == sourceBranchId.Value)
            ? await context.UsedBattery.AsNoTracking()
                .Where(stock => stock.BranchId == sourceBranchId.Value && stock.Quantity > 0)
                .OrderBy(stock => stock.Amperage)
                .Select(stock => new UsedBatteryMovementInput
                {
                    UsedBatteryId = stock.Id,
                    Amperage = stock.Amperage,
                    AvailableQuantity = stock.Quantity
                })
                .ToListAsync()
            : [];

        return new PartialViewResult
        {
            ViewName = "_QuickMoveItems",
            ViewData = new Microsoft.AspNetCore.Mvc.ViewFeatures.ViewDataDictionary<List<UsedBatteryMovementInput>>(ViewData, items)
        };
    }

    public async Task<IActionResult> OnPostAsync()
    {
        await LoadPageAsync();

        if (!SourceBranchId.HasValue || !await context.Branch.AnyAsync(branch => branch.Id == SourceBranchId.Value))
        {
            ModelState.AddModelError(nameof(SourceBranchId), "لطفاً شعبه مبدأ را انتخاب کنید.");
        }

        if (!DestinationBranchId.HasValue || !await context.Branch.AnyAsync(branch => branch.Id == DestinationBranchId.Value))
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

        if (Items.Count == 0 || Items.Any(item => item.UsedBatteryId <= 0 || item.Amperage <= 0) ||
            Items.Select(item => item.UsedBatteryId).Distinct().Count() != Items.Count)
        {
            ModelState.AddModelError(nameof(Items), "فهرست باتری‌های انتخاب‌شده معتبر نیست.");
        }

        if (!Items.Any(item => item.QuantityToMove > 0))
        {
            ModelState.AddModelError(nameof(Items), "تعداد حداقل یک آمپراژ را وارد کنید.");
        }

        if (!ModelState.IsValid)
        {
            await LoadPageAsync();
            return Page();
        }

        var selectedItems = Items.Where(item => item.QuantityToMove > 0).ToList();
        var ids = selectedItems.Select(item => item.UsedBatteryId).ToArray();
        var sourceStock = await context.UsedBattery
            .Where(stock => stock.BranchId == SourceBranchId!.Value && ids.Contains(stock.Id))
            .ToDictionaryAsync(stock => stock.Id);

        foreach (var item in selectedItems)
        {
            if (!sourceStock.TryGetValue(item.UsedBatteryId, out var stock) ||
                stock.Amperage != item.Amperage || stock.Quantity < item.QuantityToMove)
            {
                ModelState.AddModelError(nameof(Items), "موجودی یک یا چند باتری کافی نیست یا تغییر کرده است.");
                break;
            }
        }

        if (!ModelState.IsValid)
        {
            await LoadPageAsync();
            return Page();
        }

        var amperages = selectedItems.Select(item => sourceStock[item.UsedBatteryId].Amperage).Distinct().ToArray();
        var destinationStock = await context.UsedBattery
            .Where(stock => stock.BranchId == DestinationBranchId!.Value && amperages.Contains(stock.Amperage))
            .ToDictionaryAsync(stock => stock.Amperage);

        foreach (var item in selectedItems)
        {
            var fromBranch = sourceStock[item.UsedBatteryId];
            fromBranch.Quantity -= item.QuantityToMove;

            if (destinationStock.TryGetValue(fromBranch.Amperage, out var toBranch))
            {
                toBranch.Quantity = checked(toBranch.Quantity + item.QuantityToMove);
            }
            else
            {
                toBranch = new UsedBattery
                {
                    BranchId = DestinationBranchId!.Value,
                    Amperage = fromBranch.Amperage,
                    Quantity = item.QuantityToMove
                };
                context.UsedBattery.Add(toBranch);
                destinationStock.Add(fromBranch.Amperage, toBranch);
            }

            context.WarehouseMovement.Add(new WarehouseMovement
            {
                Date = DateTime.Now,
                SourceBranchId = SourceBranchId.Value,
                DestinationBranchId = DestinationBranchId.Value,
                Amperage = fromBranch.Amperage,
                Quantity = item.QuantityToMove,
                MovementType = MovementType.Transfer,
                Source = MovementSourceOrDestination.Branch,
                Destination = MovementSourceOrDestination.Branch,
                MovementReason = MovementReason.Value,
                BatteryType = BatteryType.Used,
                Battery = fromBranch.Amperage.ToString(),
                Description = "انتقال سریع باتری برق‌دار بین شعب"
            });
        }

        await context.SaveChangesAsync();
        TempData["success"] = "باتری‌های برق‌دار انتخاب‌شده با موفقیت بین شعب منتقل شدند.";
        return RedirectToPage("./Index");
    }

    private async Task LoadPageAsync()
    {
        Branches = new SelectList(
            await context.Branch.AsNoTracking().OrderBy(branch => branch.Name).ToListAsync(),
            "Id",
            "Name");

        if (!SourceBranchId.HasValue || Items.Count == 0)
        {
            return;
        }

        var ids = Items.Select(item => item.UsedBatteryId).Distinct().ToArray();
        var availableStock = await context.UsedBattery.AsNoTracking()
            .Where(stock => stock.BranchId == SourceBranchId.Value && ids.Contains(stock.Id))
            .ToDictionaryAsync(stock => stock.Id);

        foreach (var item in Items)
        {
            if (availableStock.TryGetValue(item.UsedBatteryId, out var stock))
            {
                item.Amperage = stock.Amperage;
                item.AvailableQuantity = stock.Quantity;
            }
            else
            {
                item.AvailableQuantity = 0;
            }
        }
    }
}

public class UsedBatteryMovementInput
{
    public int UsedBatteryId { get; set; }
    public int Amperage { get; set; }

    [Range(0, int.MaxValue, ErrorMessage = "تعداد نمی‌تواند منفی باشد.")]
    public int QuantityToMove { get; set; }

    public int AvailableQuantity { get; set; }
}
