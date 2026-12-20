using BatteryPeykCustomers.Data;
using BatteryPeykCustomers.Helpers.Enums;
using BatteryPeykCustomers.Model;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace BatteryPeykCustomers.Pages.Admin.NewBatteries
{
    public class MoveModel : PageModel
    {
        private readonly ApplicationDbContext _context;

        public MoveModel(ApplicationDbContext context)
        {
            _context = context;
        }

        [BindProperty]
        public NewBattery Battery { get; set; } = default!;

        [BindProperty]
        public WarehouseMovement Movement { get; set; } = default!;

        public async Task<IActionResult> OnGetAsync(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }


            var battery = await _context.NewBattery
                .Include(b => b.Battery)
                .Include(b => b.Branch)
                .FirstOrDefaultAsync(m => m.Id == id);


            if (battery == null)
            {
                return NotFound();
            }

            Battery = battery;
            PopulateSelectLists();
            return Page();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            var fromBranch = await _context.NewBattery
                .Include(b => b.Battery)
                .Include(b => b.Branch)
                .FirstOrDefaultAsync(m => m.Id == Battery.Id);

            if (fromBranch == null)
            {
                return NotFound();
            }

            Battery = fromBranch;
            PopulateSelectLists();

            if (!ModelState.IsValid)
            {
                return Page();
            }

            if (!Movement.Quantity.HasValue || Movement.Quantity.Value <= 0)
            {
                ModelState.AddModelError("Movement.Quantity", "تعداد باید بیشتر از صفر باشد.");
                return Page();
            }

            if (fromBranch.Quantity < Movement.Quantity.Value)
            {
                ModelState.AddModelError("", "موجودی باتری کافی نیست.");
                return Page();
            }

            fromBranch.Quantity -= Movement.Quantity.Value;

            var toBranch = await _context.NewBattery
              .Where(b => b.BranchId == Movement.DestinationBranchId && b.BatteryId == fromBranch.BatteryId)
              .FirstOrDefaultAsync();
            if (toBranch == null)
            {
                toBranch = new NewBattery
                {
                    BranchId = Movement.DestinationBranchId ?? 1,
                    BatteryId = fromBranch.BatteryId,
                    Quantity = Movement.Quantity.Value
                };
                _context.NewBattery.Add(toBranch);
            }
            else
            {
                toBranch.Quantity += Movement.Quantity.Value;
            }

            try
            {
                var movement = new WarehouseMovement
                {
                    Date = DateTime.Now,
                    SourceBranchId = fromBranch.BranchId,
                    DestinationBranchId = Movement.DestinationBranchId,
                    //BatteryCategory = Battery.Battery.BatteryCategory,
                    Quantity = Movement.Quantity.Value,
                    MovementType = MovementType.Transfer,
                    Source = MovementSourceOrDestination.Branch,
                    Destination = MovementSourceOrDestination.Branch,
                    MovementReason = Movement.MovementReason,
                    BatteryType = BatteryType.New,
                    Description = "انتقال بین شعب",
                    Battery = fromBranch.Battery.Title
                };

                _context.WarehouseMovement.Add(movement);
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!BatteryExists(fromBranch.Id))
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

        private void PopulateSelectLists()
        {
            ViewData["BatteryId"] = new SelectList(_context.Battery.OrderBy(c => c.Title), "Id", "Title");
            ViewData["BranchId"] = new SelectList(_context.Branch.OrderBy(c => c.Name), "Id", "Name");
        }

        private bool BatteryExists(int id)
        {
            return _context.NewBattery.Any(e => e.Id == id);
        }
    }
}
