using System.ComponentModel.DataAnnotations;
using BatteryPeykCustomers.Data;
using BatteryPeykCustomers.Helpers.Enums;
using BatteryPeykCustomers.Model;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace BatteryPeykCustomers.Pages.Admin.NewBatteries;

public class QuickSupplyModel(ApplicationDbContext context) : PageModel
{
    [BindProperty]
    public int? BranchId { get; set; }

    [BindProperty]
    public int? SelectedBrandId { get; set; }

    [BindProperty]
    public List<SupplyQuantityInput> Items { get; set; } = [];

    public IList<Battery> Batteries { get; private set; } = [];
    public SelectList Branches { get; private set; } = default!;
    public SelectList BrandOptions { get; private set; } = default!;

    public async Task OnGetAsync()
    {
        await LoadPageAsync();
    }

    public async Task<IActionResult> OnPostFilterAsync()
    {
        await LoadPageAsync();

        if (SelectedBrandId.HasValue && !await context.Brand.AnyAsync(brand => brand.Id == SelectedBrandId.Value))
        {
            ModelState.AddModelError(nameof(SelectedBrandId), "برند انتخاب‌شده معتبر نیست.");
        }

        return Page();
    }

    public async Task<IActionResult> OnPostAsync()
    {
        await LoadPageAsync();

        if (!BranchId.HasValue || !await context.Branch.AnyAsync(branch => branch.Id == BranchId.Value))
        {
            ModelState.AddModelError(nameof(BranchId), "لطفاً شعبه را انتخاب کنید.");
        }

        var batteryIds = Items.Select(item => item.BatteryId).ToArray();
        if (batteryIds.Length == 0 || batteryIds.Distinct().Count() != batteryIds.Length)
        {
            ModelState.AddModelError(nameof(Items), "فهرست باتری‌ها معتبر نیست.");
        }

        var batteries = await context.Battery
            .Where(battery => batteryIds.Contains(battery.Id))
            .ToDictionaryAsync(battery => battery.Id);

        if (batteries.Count != batteryIds.Distinct().Count())
        {
            ModelState.AddModelError(nameof(Items), "یک یا چند باتری انتخاب‌شده معتبر نیست.");
        }

        if (!Items.Any(item => item.Quantity > 0))
        {
            ModelState.AddModelError(nameof(Items), "تعداد حداقل یک باتری را وارد کنید.");
        }

        if (!ModelState.IsValid)
        {
            return Page();
        }

        var stockByBattery = await context.NewBattery
            .Where(stock => stock.BranchId == BranchId!.Value && batteryIds.Contains(stock.BatteryId))
            .ToDictionaryAsync(stock => stock.BatteryId);

        foreach (var item in Items.Where(item => item.Quantity > 0))
        {
            var battery = batteries[item.BatteryId];
            if (stockByBattery.TryGetValue(item.BatteryId, out var stock))
            {
                stock.Quantity = checked(stock.Quantity + item.Quantity);
            }
            else
            {
                stock = new NewBattery
                {
                    BatteryId = item.BatteryId,
                    BranchId = BranchId!.Value,
                    Quantity = item.Quantity,
                    AlertQuantity = 0
                };
                context.NewBattery.Add(stock);
                stockByBattery.Add(item.BatteryId, stock);
            }

            context.WarehouseMovement.Add(new WarehouseMovement
            {
                Date = DateTime.Now,
                DestinationBranchId = BranchId.Value,
                Quantity = item.Quantity,
                MovementType = MovementType.In,
                Source = MovementSourceOrDestination.Supplier,
                Destination = MovementSourceOrDestination.Branch,
                MovementReason = MovementReason.NewSupply,
                BatteryType = BatteryType.New,
                BatteryCategory = battery.BatteryCategory,
                Battery = battery.Title,
                Description = "ورود سریع بار جدید"
            });
        }

        await context.SaveChangesAsync();
        TempData["success"] = "موجودی باتری‌ها با موفقیت به‌روزرسانی شد.";
        return RedirectToPage("./Index");
    }

    private async Task LoadPageAsync()
    {
        Batteries = await context.Battery
            .Include(battery => battery.Brand)
            .OrderBy(battery => battery.Brand!.Title)
            .ThenBy(battery => battery.Title)
            .ToListAsync();

        Branches = new SelectList(
            await context.Branch.OrderBy(branch => branch.Name).ToListAsync(),
            "Id",
            "Name",
            BranchId);

        BrandOptions = new SelectList(
            await context.Brand.OrderBy(brand => brand.Title).ToListAsync(),
            "Id",
            "Title",
            SelectedBrandId);

        if (Items.Count == 0)
        {
            Items = Batteries
                .Select(battery => new SupplyQuantityInput { BatteryId = battery.Id })
                .ToList();
        }
    }
}

public class SupplyQuantityInput
{
    [Range(1, int.MaxValue)]
    public int BatteryId { get; set; }

    [Range(0, int.MaxValue, ErrorMessage = "تعداد نمی‌تواند منفی باشد.")]
    public int Quantity { get; set; }
}
