using BatteryPeykCustomers.Data;
using BatteryPeykCustomers.Model;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace BatteryPeykCustomers.Pages.Admin.WarrantyBatteries;

public class DeleteModel : PageModel
{
    private readonly ApplicationDbContext _context;

    public DeleteModel(ApplicationDbContext context)
    {
        _context = context;
    }

    [BindProperty]
    public WarrantyBattery WarrantyBattery { get; set; } = default!;

    public async Task<IActionResult> OnGetAsync(int? id)
    {
        if (id is null)
        {
            return NotFound();
        }

        var warrantybattery = await _context.WarrantyBattery.FirstOrDefaultAsync(m => m.Id == id);
        if (warrantybattery is null)
        {
            return NotFound();
        }
        else
        {
            WarrantyBattery = warrantybattery;
        }

        return Page();
    }

    public async Task<IActionResult> OnPostAsync(int? id)
    {
        if (id is null)
        {
            return NotFound();
        }

        var warrantybattery = await _context.WarrantyBattery.FindAsync(id);
        if (warrantybattery != null)
        {
            WarrantyBattery = warrantybattery;
            _context.WarrantyBattery.Remove(WarrantyBattery);
            await _context.SaveChangesAsync();
        }

        return RedirectToPage("./Index");
    }
}
