using BatteryPeykCustomers.Data;
using BatteryPeykCustomers.Model;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace BatteryPeykCustomers.Pages.Admin.Batteries;

public class EditModel : PageModel
{
    private readonly ApplicationDbContext _context;

    public EditModel(ApplicationDbContext context)
    {
        _context = context;
    }

    [BindProperty]
    public Battery Battery { get; set; } = default!;

    public async Task<IActionResult> OnGetAsync(int? id)
    {
        var amperQuery = _context.Amper.OrderBy(c => c.Title) as IQueryable<Amper>;
        var titleQuery = _context.Brand.OrderBy(c => c.Title) as IQueryable<Brand>;


        ViewData["AmperId"] = new SelectList(await amperQuery.ToListAsync(), "Id", "Title");
        ViewData["BrandId"] = new SelectList(await titleQuery.ToListAsync(), "Id", "Title");

        if (id is null)
        {
            return NotFound();
        }

        var battery = await _context.Battery.FirstOrDefaultAsync(m => m.Id == id);

        if (battery is null)
        {
            return NotFound();
        }
        Battery = battery;
        return Page();
    }

    // To protect from overposting attacks, enable the specific properties you want to bind to.
    // For more details, see https://aka.ms/RazorPagesCRUD.
    public async Task<IActionResult> OnPostAsync()
    {
        if (!ModelState.IsValid)
        {
            return Page();
        }

        _context.Attach(Battery).State = EntityState.Modified;

        try
        {
            Battery.Title = _context.Brand.Find(Battery.BrandId)!.Title + " "
                  + _context.Amper.Find(Battery.AmperId)!.Title;
            await _context.SaveChangesAsync();

        }
        catch (DbUpdateConcurrencyException)
        {
            if (!BatteryExists(Battery.Id))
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

    private bool BatteryExists(int id)
    {
        return _context.Battery.Any(e => e.Id == id);
    }
}
