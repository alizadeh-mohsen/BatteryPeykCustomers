using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using BatteryPeykCustomers.Model;
using BatteryPeykCustomers.Data;

namespace BatteryPeykCustomers.Pages.Admin.WarehouseMovements;

public class DeleteModel : PageModel
{
    private readonly ApplicationDbContext _context;

    public DeleteModel(ApplicationDbContext context)
    {
        _context = context;
    }

    [BindProperty]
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

    public async Task<IActionResult> OnPostAsync(int? id)
    {
        if (id is null)
        {
            return NotFound();
        }

        var warehousemovement = await _context.WarehouseMovement.FindAsync(id);
        if (warehousemovement != null)
        {
            WarehouseMovement = warehousemovement;
            _context.WarehouseMovement.Remove(WarehouseMovement);
            await _context.SaveChangesAsync();
        }

        return RedirectToPage("./Index");
    }
}
