using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using BatteryPeykCustomers.Model;
using BatteryPeykCustomers.Data;

namespace BatteryPeykCustomers.Pages.Admin.OldBatteries;

public class EditModel : PageModel
{
    private readonly ApplicationDbContext _context;

    public EditModel(ApplicationDbContext context)
    {
        _context = context;
    }

    [BindProperty]
    public OldBattery OldBattery { get; set; } = default!;

    public async Task<IActionResult> OnGetAsync(int? id)
    {
        if (id is null)
        {
            return NotFound();
        }

        var oldbattery = await _context.OldBattery.FirstOrDefaultAsync(m => m.Id == id);
        if (oldbattery is null)
        {
            return NotFound();
        }
        OldBattery = oldbattery;
        await PopulateBranchesAsync();
        return Page();
    }

    // To protect from overposting attacks, enable the specific properties you want to bind to.
    // For more details, see https://aka.ms/RazorPagesCRUD.
    public async Task<IActionResult> OnPostAsync()
    {
        if (!ModelState.IsValid)
        {
            await PopulateBranchesAsync();
            return Page();
        }

        _context.Attach(OldBattery).State = EntityState.Modified;

        try
        {
            await _context.SaveChangesAsync();
        }
        catch (DbUpdateConcurrencyException)
        {
            if (!OldBatteryExists(OldBattery.Id))
            {
                return NotFound();
            }
            else
            {
                throw;
            }
        }

        return RedirectToPage("./Index");
    }

    private async Task PopulateBranchesAsync()
    {
        var branches = await _context.Branch.OrderBy(branch => branch.Name).ToListAsync();
        ViewData["Branches"] = new SelectList(branches, "Id", "Name", OldBattery.BranchId);
    }

    private bool OldBatteryExists(int id)
    {
        return _context.OldBattery.Any(e => e.Id == id);
    }
}
