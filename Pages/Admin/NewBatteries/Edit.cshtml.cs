using BatteryPeykCustomers.Data;
using BatteryPeykCustomers.Model;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace BatteryPeykCustomers.Pages.Admin.NewBatteries
{
    public class EditModel : PageModel
    {
        private readonly ApplicationDbContext _context;

        public EditModel(ApplicationDbContext context)
        {
            _context = context;
        }

        [BindProperty]
        public NewBattery Battery { get; set; } = default!;

        public async Task<IActionResult> OnGetAsync(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var battery = await _context.NewBattery
                .FirstOrDefaultAsync(m => m.Id == id);
            if (battery == null)
            {
                return NotFound();
            }
            Battery = battery;
            ViewData["AmperId"] = new SelectList(_context.Amper.OrderBy(c => c.Amperage), "Id", "Title");
            ViewData["BrandId"] = new SelectList(_context.Brand.OrderBy(c => c.Title), "Id", "Title");
            ViewData["BranchId"] = new SelectList(_context.Branch.OrderBy(c => c.Name), "Id", "Name");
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
                //var movement = new Movement
                //{
                //    MovementType = MovementType.In,
                //    MovementReason = MovementReason.Edit,
                //    Quantity = Battery.Quantity,
                //    Date = DateTime.Now,
                //    Description = "ویرایش دستی",
                //    BranchId = Battery.BranchId,
                //    Battery = $"{Battery.Brand?.Title} {Battery.Amper?.Title}"
                //};

                //_context.Movement.Add(movement);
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
            return _context.NewBattery.Any(e => e.Id == id);
        }
    }
}
