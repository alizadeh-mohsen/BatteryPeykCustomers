using BatteryPeykCustomers.Data;
using BatteryPeykCustomers.Helpers.Enums;
using BatteryPeykCustomers.Model;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace BatteryPeykCustomers.Pages.Admin.WarrantyBatteries
{
    public class MoveModel : PageModel
    {
        private readonly ApplicationDbContext _context;

        public MoveModel(ApplicationDbContext context)
        {
            _context = context;
        }

        [BindProperty]
        public WarrantyBattery Battery { get; set; } = default!;

        [BindProperty]
        public WarehouseMovement Movement { get; set; } = default!;

        public async Task<IActionResult> OnGetAsync(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }


            var battery = await _context.WarrantyBattery
                .Include(b => b.Battery)
                .Include(b => b.Branch)
                .FirstOrDefaultAsync(m => m.Id == id);


            if (battery == null)
            {
                return NotFound();
            }

            Battery = battery;
            ViewData["BatteryId"] = new SelectList(_context.Battery.OrderBy(c => c.Title), "Id", "Title");
            ViewData["BranchId"] = new SelectList(_context.Branch.OrderBy(c => c.Name), "Id", "Name");
            return Page();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
            {
                return Page();
            }
            if (Battery.Quantity < Movement.Quantity)
            {
                ModelState.AddModelError("", "موجودی باتری کافی نیست.");
                return Page();
            }
            var fromBranch = await _context.WarrantyBattery
                .Include(b => b.Battery)
              .FirstOrDefaultAsync(m => m.Id == Battery.Id);

            fromBranch.Quantity -= Movement.Quantity ?? 0;
            _context.Attach(fromBranch).State = EntityState.Modified;


            var toBranch = await _context.WarrantyBattery
              .Where(b => b.BranchId == Movement.DestinationBranchId && b.BatteryId == fromBranch.BatteryId)
              .FirstOrDefaultAsync();
            if (toBranch == null)
            {
                toBranch = new WarrantyBattery
                {
                    BranchId = Movement.DestinationBranchId ?? 1,
                    BatteryId = fromBranch.BatteryId,
                    Quantity = Movement.Quantity ?? 0,
                    WarrantyType = fromBranch.WarrantyType
                };
                _context.WarrantyBattery.Add(toBranch);
            }
            else
            {
                toBranch.Quantity += Movement.Quantity ?? 0;
                _context.Attach(toBranch).State = EntityState.Modified;
            }

            try
            {
                var movement = new WarehouseMovement
                {
                    Date = DateTime.Now,
                    SourceBranchId = fromBranch.BranchId,
                    DestinationBranchId = Movement.DestinationBranchId,
                    //BatteryCategory = Battery.Battery.BatteryCategory,
                    Quantity = Movement.Quantity,
                    MovementType = MovementType.Transfer,
                    Source = MovementSourceOrDestination.Branch,
                    Destination = MovementSourceOrDestination.Branch,
                    MovementReason = Movement.MovementReason,
                    BatteryType = BatteryType.Warranty,
                    Description = "انتقال بین شعب",
                    Battery = fromBranch.Battery.Title
                };

                _context.WarehouseMovement.Add(movement);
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
