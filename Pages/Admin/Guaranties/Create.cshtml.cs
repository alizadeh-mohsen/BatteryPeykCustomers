using BatteryPeykCustomers.Data;
using BatteryPeykCustomers.Model;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace BatteryPeykCustomers.Pages.Admin.Guaranties
{
    public class CreateModel : PageModel
    {
        private readonly ApplicationDbContext _context;

        public CreateModel(BatteryPeykCustomers.Data.ApplicationDbContext context)
        {
            _context = context;
        }

        public IActionResult OnGet()
        {
            ViewData["AmperId"] = new SelectList(_context.Amper, "Id", "Title");
            ViewData["CompanyId"] = new SelectList(_context.Brand, "Id", "Title");
            return Page();
        }

        [BindProperty]
        public Warranty Guarranty { get; set; } = default!;

        // For more information, see https://aka.ms/RazorPagesCRUD.
        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
            {
                return Page();
            }

            _context.Warranty.Add(Guarranty);
            await _context.SaveChangesAsync();

            return RedirectToPage("./Index");
        }
    }
}
