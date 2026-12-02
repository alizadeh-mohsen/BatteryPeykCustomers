using BatteryPeykCustomers.Data;
using BatteryPeykCustomers.Model;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace BatteryPeykCustomers.Pages.Admin.NewBatteries
{
    public class NewModel : PageModel
    {
        private readonly ApplicationDbContext _context;

        public NewModel(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> OnGetAsync()
        {
            ViewData["AmperId"] = new SelectList(_context.Amper.OrderBy(c => c.Amperage), "Id", "Title");
            ViewData["BrandId"] = new SelectList(_context.Brand.OrderBy(c => c.Title), "Id", "Title");
            ViewData["BranchId"] = new SelectList(_context.Branch.OrderBy(c => c.Name), "Id", "Name");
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


                var dbBattery = _context.NewBattery
                    .FirstOrDefault(b => b.BranchId == Battery.BranchId &&
                                    b.AmperId == Battery.AmperId &&
                                    b.BrandId == Battery.BrandId);
                if (dbBattery == null)
                {
                    TempData["error"] = "باتری یافت نشد";
                    return await OnGetAsync();
                }
                else
                {

                    //var movement = new Movement
                    //{
                    //    MovementType = MovementType.In,
                    //    MovementReason = MovementReason.NewSupply,
                    //    Quantity = Battery.Quantity,
                    //    Date = DateTime.Now,
                    //    Description = "بار جدید",
                    //    BranchId = Battery.BranchId,
                    //    Battery = $"{Battery.Brand?.Title} {Battery.Amper?.Title}",
                    //    Source = MovementSourceOrDestination.Supplier,
                    //    Destination = MovementSourceOrDestination.Branch
                    //};

                    //_context.Movement.Add(movement);
                    dbBattery.Quantity += Battery.Quantity;
                    await _context.SaveChangesAsync();

                    return RedirectToPage("./Index");
                }
            }
            catch (Exception ex)
            {
                return Page();
            }
        }
    }
}
