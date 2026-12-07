using BatteryPeykCustomers.Data;
using BatteryPeykCustomers.Model;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace BatteryPeykCustomers.Pages.Admin.Deliveries;

public class DeleteModel : PageModel
{
    private readonly ApplicationDbContext _context;

    public DeleteModel(ApplicationDbContext context)
    {
        _context = context;
    }

    [BindProperty]
    public Delivery Delivery { get; set; } = default!;

    public async Task<IActionResult> OnGetAsync(int? id)
    {
        if (id is null)
        {
            return NotFound();
        }

        var delivery = await _context.Delivery.FirstOrDefaultAsync(m => m.Id == id);
        if (delivery is null)
        {
            return NotFound();
        }
        else
        {
            Delivery = delivery;
        }

        return Page();
    }

    public async Task<IActionResult> OnPostAsync(int? id)
    {
        if (id is null)
        {
            return NotFound();
        }

        var delivery = await _context.Delivery.FindAsync(id);
        if (delivery != null)
        {
            Delivery = delivery;
            _context.Delivery.Remove(Delivery);
            await _context.SaveChangesAsync();
        }

        return RedirectToPage("./Index");
    }
}
