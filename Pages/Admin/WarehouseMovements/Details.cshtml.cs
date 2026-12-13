using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using BatteryPeykCustomers.Model;
using BatteryPeykCustomers.Data;

namespace BatteryPeykCustomers.Pages.Admin.WarehouseMovements;

public class DetailsModel : PageModel
{
    private readonly ApplicationDbContext _context;
    public DetailsModel(ApplicationDbContext context)
    {
        _context = context;
    }

    public WarehouseMovement WarehouseMovement { get; set; } = default!;

    public async Task<IActionResult> OnGetAsync(int? id)
    {
        if (id is null)
        {
            return NotFound();
        }

        var warehousemovement = await _context.WarehouseMovement.FirstOrDefaultAsync(m => m.Id == id);
        if (warehousemovement is null)
        {
            return NotFound();
        }
        else
        {
            WarehouseMovement = warehousemovement;
        }

        return Page();
    }
}
