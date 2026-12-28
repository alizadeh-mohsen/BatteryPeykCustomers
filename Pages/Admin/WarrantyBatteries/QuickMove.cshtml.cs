using BatteryPeykCustomers.Data;
using BatteryPeykCustomers.Helpers.Enums;
using BatteryPeykCustomers.Model;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;

namespace BatteryPeykCustomers.Pages.Admin.WarrantyBatteries;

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
    public List<WarrantyBatteryMovementInput> Items { get; set; } = [];

    public SelectList Branches { get; private set; } = default!;

    public async Task OnGetAsync() => await LoadPageAsync();

    public async Task<IActionResult> OnGetStockAsync(int? sourceBranchId)
    {
        var items = sourceBranchId.HasValue && await context.Branch.AnyAsync(branch => branch.Id == sourceBranchId.Value)
            ? await context.WarrantyBattery.AsNoTracking()
                .Where(stock => stock.BranchId == sourceBranchId.Value && stock.Quantity > 0)
                .Include(stock => stock.Battery)
                .OrderBy(stock => stock.Battery!.Title)
                .Select(stock => new WarrantyBatteryMovementInput
                {
                    WarrantyBatteryId = stock.Id,
                    BatteryId = stock.BatteryId,
                    BatteryTitle = stock.Battery!.Title ?? string.Empty,
                    WarrantyType = stock.WarrantyType,
                    AvailableQuantity = stock.Quantity
                })
                .ToListAsync()
            : [];

        return new PartialViewResult
        {
            ViewName = "_QuickMoveItems",
            ViewData = new Microsoft.AspNetCore.Mvc.ViewFeatures.ViewDataDictionary<List<WarrantyBatteryMovementInput>>(ViewData, items)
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

        if (Items.Count == 0 || Items.Any(item => item.WarrantyBatteryId <= 0 || item.BatteryId <= 0) ||
            Items.Select(item => item.WarrantyBatteryId).Distinct().Count() != Items.Count)
        {
            ModelState.AddModelError(nameof(Items), "فهرست باتری‌های انتخاب‌شده معتبر نیست.");
        }

        if (!Items.Any(item => item.QuantityToMove > 0))
        {
            ModelState.AddModelError(nameof(Items), "تعداد حداقل یک باتری را وارد کنید.");
        }

        if (!ModelState.IsValid)
        {
            await LoadPageAsync();
            return Page();
        }

        var selectedItems = Items.Where(item => item.QuantityToMove > 0).ToList();
        var ids = selectedItems.Select(item => item.WarrantyBatteryId).ToArray();
        var sourceStock = await context.WarrantyBattery
            .Include(stock => stock.Battery)
            .Where(stock => stock.BranchId == SourceBranchId!.Value && ids.Contains(stock.Id))
            .ToDictionaryAsync(stock => stock.Id);

        foreach (var item in selectedItems)
        {
            if (!sourceStock.TryGetValue(item.WarrantyBatteryId, out var stock) ||
                stock.BatteryId != item.BatteryId || stock.WarrantyType != item.WarrantyType ||
                stock.Quantity < item.QuantityToMove)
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

        var batteryIds = selectedItems.Select(item => sourceStock[item.WarrantyBatteryId].BatteryId).Distinct().ToArray();
        var destinationStock = await context.WarrantyBattery
            .Where(stock => stock.BranchId == DestinationBranchId!.Value && batteryIds.Contains(stock.BatteryId))
            .ToDictionaryAsync(stock => stock.BatteryId);

        foreach (var item in selectedItems)
        {
            var fromBranch = sourceStock[item.WarrantyBatteryId];
            if (destinationStock.TryGetValue(fromBranch.BatteryId, out var existingDestination) &&
                existingDestination.WarrantyType != fromBranch.WarrantyType)
            {
                ModelState.AddModelError(nameof(Items), $"نوع گارانتی باتری «{fromBranch.Battery?.Title}» در شعبه مقصد متفاوت است و امکان ادغام موجودی وجود ندارد.");
            }
        }

        if (!ModelState.IsValid)
        {
            await LoadPageAsync();
            return Page();
        }

        foreach (var item in selectedItems)
        {
            var fromBranch = sourceStock[item.WarrantyBatteryId];
            fromBranch.Quantity -= item.QuantityToMove;

            if (destinationStock.TryGetValue(fromBranch.BatteryId, out var toBranch))
            {
                toBranch.Quantity = checked(toBranch.Quantity + item.QuantityToMove);
            }
            else
            {
                toBranch = new WarrantyBattery
                {
                    BranchId = DestinationBranchId!.Value,
                    BatteryId = fromBranch.BatteryId,
                    Quantity = item.QuantityToMove,
                    WarrantyType = fromBranch.WarrantyType
                };
                context.WarrantyBattery.Add(toBranch);
                destinationStock.Add(fromBranch.BatteryId, toBranch);
            }

            context.WarehouseMovement.Add(new WarehouseMovement
            {
                Date = DateTime.Now,
                SourceBranchId = SourceBranchId.Value,
                DestinationBranchId = DestinationBranchId.Value,
                Quantity = item.QuantityToMove,
                MovementType = MovementType.Transfer,
                Source = MovementSourceOrDestination.Branch,
                Destination = MovementSourceOrDestination.Branch,
                MovementReason = MovementReason.Value,
                BatteryType = BatteryType.Warranty,
                BatteryCategory = fromBranch.Battery!.BatteryCategory,
                Battery = fromBranch.Battery.Title,
                Description = "انتقال سریع باتری معیوب بین شعب"
            });
        }

        await context.SaveChangesAsync();
        TempData["success"] = "باتری‌های معیوب انتخاب‌شده با موفقیت بین شعب منتقل شدند.";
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

        var ids = Items.Select(item => item.WarrantyBatteryId).Distinct().ToArray();
        var availableStock = await context.WarrantyBattery.AsNoTracking()
            .Include(stock => stock.Battery)
            .Where(stock => stock.BranchId == SourceBranchId.Value && ids.Contains(stock.Id))
            .ToDictionaryAsync(stock => stock.Id);

        foreach (var item in Items)
        {
            if (availableStock.TryGetValue(item.WarrantyBatteryId, out var stock))
            {
                item.BatteryId = stock.BatteryId;
                item.BatteryTitle = stock.Battery?.Title ?? string.Empty;
                item.WarrantyType = stock.WarrantyType;
                item.AvailableQuantity = stock.Quantity;
            }
            else
            {
                item.AvailableQuantity = 0;
            }
        }
    }
}

public class WarrantyBatteryMovementInput
{
    public int WarrantyBatteryId { get; set; }
    public int BatteryId { get; set; }
    public string BatteryTitle { get; set; } = string.Empty;
    public WarrantyType WarrantyType { get; set; }

    [Range(0, int.MaxValue, ErrorMessage = "تعداد نمی‌تواند منفی باشد.")]
    public int QuantityToMove { get; set; }

    public int AvailableQuantity { get; set; }
}
