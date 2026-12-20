using BatteryPeykCustomers.Data;
using BatteryPeykCustomers.Model;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace BatteryPeykCustomers.Pages.Admin.OldBatteries;

public class CreateModel(ApplicationDbContext context) : PageModel
{

    public async Task<IActionResult> OnGetAsync()
    {
        var branchesQuery = context.Branch.OrderBy(c => c.Name) as IQueryable<Branch>;
        var branches = await branchesQuery.ToListAsync();
        ViewData["Branches"] = new SelectList(branches, "Id", "Name");
        return Page();
    }

    [BindProperty]
    public OldBattery OldBattery { get; set; } = default!;

    // To protect from overposting attacks, see https://aka.ms/RazorPagesCRUD.
    public async Task<IActionResult> OnPostAsync()
    {
        if (!ModelState.IsValid)
        {
            return Page();
        }



        context.OldBattery.Add(OldBattery);
        await context.SaveChangesAsync();

        return RedirectToPage("./Index");
    }
}
