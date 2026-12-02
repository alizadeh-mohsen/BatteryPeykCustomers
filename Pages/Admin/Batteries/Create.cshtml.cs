using BatteryPeykCustomers.Data;
using BatteryPeykCustomers.Model;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace BatteryPeykCustomers.Pages.Admin.Batteries;

public class CreateModel : PageModel
{
    private readonly ApplicationDbContext _context;

    public CreateModel(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<IActionResult> OnGetAsync()
    {
        var amperQuery = _context.Amper.OrderBy(c => c.Title) as IQueryable<Amper>;
        var titleQuery = _context.Brand.OrderBy(c => c.Title) as IQueryable<Brand>;


        ViewData["AmperId"] = new SelectList(await amperQuery.ToListAsync(), "Id", "Title");
        ViewData["BrandId"] = new SelectList(await titleQuery.ToListAsync(), "Id", "Title");
        return Page();

    }

    [BindProperty]
    public Battery Battery { get; set; } = default!;

    // To protect from overposting attacks, see https://aka.ms/RazorPagesCRUD.
    public async Task<IActionResult> OnPostAsync()
    {
        if (!ModelState.IsValid)
        {
            return Page();
        }
        var dbBattery = _context.Battery
                        .FirstOrDefault(b => b.BrandId == Battery.BrandId && b.AmperId == Battery.AmperId);

        if (dbBattery != null)
        {
            TempData["error"] = "باتری قبلاً ثبت شده است.";
            return await OnGetAsync();
        }
        else
        {
            Battery.Title = _context.Brand.Find(Battery.BrandId)!.Title + " "
                + _context.Amper.Find(Battery.AmperId)!.Title;


            _context.Battery.Add(Battery);
            await _context.SaveChangesAsync();

            return RedirectToPage("./Index");
        }
    }
}
