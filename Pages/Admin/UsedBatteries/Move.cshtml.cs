using BatteryPeykCustomers.Data;
using BatteryPeykCustomers.Helpers.Enums;
using BatteryPeykCustomers.Model;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace BatteryPeykCustomers.Pages.Admin.UsedBatteries
{
    public class MoveModel : PageModel
    {
        private readonly ApplicationDbContext _context;

        public MoveModel(ApplicationDbContext context)
        {
            _context = context;
        }

        [BindProperty]
        public UsedBattery Battery { get; set; } = default!;

        [BindProperty]
        public WarehouseMovement Movement { get; set; } = default!;

        public async Task<IActionResult> OnGetAsync(int id)
        {
            if (id == null)
            {
                return NotFound();
            }

            await LoadBranchesAsync(id);

            return Page();
        }


        private async Task LoadBranchesAsync(int id)
        {
            var battery = await _context.UsedBattery
              .Include(b => b.Branch)
              .FirstOrDefaultAsync(m => m.Id == id);

            Battery = battery;
            ViewData["BranchId"] = new SelectList(_context.Branch.OrderBy(c => c.Name), "Id", "Name");
        }


        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
            {
                return Page();
            }

            var fromBranch = await _context.UsedBattery
              .FirstOrDefaultAsync(b => b.Id == Battery.Id);

            if (fromBranch.Quantity < Movement.Quantity)
            {
                ModelState.AddModelError("", "موجودی باتری کافی نیست.");
                await LoadBranchesAsync(Battery.Id);
                return Page();
            }

            fromBranch.Quantity -= Movement.Quantity ?? 0;
            _context.Attach(fromBranch).State = EntityState.Modified;



            var toBranch = await _context.UsedBattery
              .Where(b => b.BranchId == Movement.DestinationBranchId && b.Amperage == fromBranch.Amperage)
              .FirstOrDefaultAsync();
            if (toBranch == null)
            {
                toBranch = new UsedBattery
                {
                    BranchId = Movement.DestinationBranchId ?? 1,
                    Amperage = fromBranch.Amperage,
                    Quantity = Movement.Quantity ?? 0
                };
                _context.UsedBattery.Add(toBranch);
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
                    BatteryType = BatteryType.Used,
                    Description = "انتقال بین شعب",
                    Battery = fromBranch.Amperage.ToString()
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
