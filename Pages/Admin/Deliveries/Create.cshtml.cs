using BatteryPeykCustomers.Data;
using BatteryPeykCustomers.Helpers.Enums;
using BatteryPeykCustomers.Model;
using BatteryPeykCustomers.Model.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace BatteryPeykCustomers.Pages.Admin.Deliveries;

public class CreateModel : PageModel
{
    private readonly ApplicationDbContext _context;

    public CreateModel(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<IActionResult> OnGetAsync()
    {
        var staffQuery = _context.Employee.Where(c => c.EmployeeType == EmployeeType.Delivery).OrderBy(c => c.Name) as IQueryable<Employee>;
        var staff = await staffQuery.ToListAsync();
        ViewData["Staff"] = new SelectList(staff, "Id", "Name");

        return Page();
    }

    [BindProperty]
    public DeliveryViewModel DeliveryViewModel { get; set; } = default!;

    // To protect from overposting attacks, see https://aka.ms/RazorPagesCRUD.
    public async Task<IActionResult> OnPostAsync()
    {

        if (!ModelState.IsValid)
        {
            return Page();
        }

        var delivery = new Delivery
        {
            Date = DeliveryViewModel.Date,
            DeliveryStaffId = DeliveryViewModel.DeliveryStaffId,
            Quantity = DeliveryViewModel.Quantity,
            Overtime = DeliveryViewModel.Overtime
        };

        var movement = new WarehouseMovement
        {
            Date = DeliveryViewModel.Date,
            SourceBranchId = null,
            DestinationBranchId = null,
            BatteryType = DeliveryViewModel.BatteryType,
            Quantity = DeliveryViewModel.Quantity,
            MovementType = DeliveryViewModel.MovementType
        };


        _context.Delivery.Add(delivery);
        _context.WarehouseMovement.Add(movement);
        await _context.SaveChangesAsync();

        return RedirectToPage("./Index");
    }
}
