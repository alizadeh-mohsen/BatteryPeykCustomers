using BatteryPeykCustomers.Data;
using BatteryPeykCustomers.Model;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace BatteryPeykCustomers.Pages.Admin.UsedBatteries;

public class CreateModel : PageModel
{
    private readonly ApplicationDbContext _context;

    public CreateModel(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<IActionResult> OnGet()
    {
        await PopulateDropdownsAsync();
        return Page();
    }

    [BindProperty]
    public UsedBattery UsedBattery { get; set; } = default!;

    // To protect from overposting attacks, see https://aka.ms/RazorPagesCRUD.
    public async Task<IActionResult> OnPostAsync()
    {
        if (!ModelState.IsValid)
        {
            return Page();
        }

        _context.UsedBattery.Add(UsedBattery);
        await _context.SaveChangesAsync();

        return RedirectToPage("./Index");
    }
    private async Task PopulateDropdownsAsync()
    {
        var branches = await _context.Branch.OrderBy(b => b.Name).ToListAsync();

        ViewData["BranchId"] = new SelectList(branches, "Id", "Name", UsedBattery?.BranchId);
    }
}
