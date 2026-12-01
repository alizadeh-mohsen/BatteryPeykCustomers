using BatteryPeykCustomers.Data;
using BatteryPeykCustomers.Model;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace BatteryPeykCustomers.Pages.Admin.Branches.NewBatteries
{
    public class NewModel : PageModel
    {
        private readonly ApplicationDbContext _context;

        public NewModel(ApplicationDbContext context)
        {
            _context = context;
        }

        public IActionResult OnGet()
        {
            ViewData["AmperId"] = new SelectList(_context.Amper.OrderBy(c => c.Amperage), "Id", "Title");
            ViewData["BrandId"] = new SelectList(_context.Brand.OrderBy(c => c.Title), "Id", "Title");
            return Page();
        }

        [BindProperty]
        public NewBattery Battery { get; set; } = default!;

        // To protect from overposting attacks, see https://aka.ms/RazorPagesCRUD
        public async Task<IActionResult> OnPostAsync()
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    return Page();
                }


                var dbBattery = _context.NewBattery.FirstOrDefault(b => b.AmperId == Battery.AmperId && b.BrandId == Battery.BrandId);

                dbBattery.Quantity += Battery.Quantity;
                await _context.SaveChangesAsync();

                return RedirectToPage("./Index");
            }
            catch (Exception ex)
            {
                return Page();
            }
        }
    }
}
