
using BatteryPeykCustomers.Data;
using BatteryPeykCustomers.Model;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace BatteryPeykCustomers.Pages.Admin.NewBatteries
{
    public class CreateModel : PageModel
    {
        private readonly ApplicationDbContext _context;

        public CreateModel(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> OnGetAsync()
        {
            var amperQuery = _context.Amper.OrderBy(c => c.Amperage) as IQueryable<Amper>;
            var titleQuery = _context.Brand.OrderBy(c => c.Title) as IQueryable<Brand>;
            var branchQuery = _context.Branch.OrderBy(c => c.Name) as IQueryable<Branch>;


            ViewData["AmperId"] = new SelectList(await amperQuery.ToListAsync(), "Id", "Title");
            ViewData["BrandId"] = new SelectList(await titleQuery.ToListAsync(), "Id", "Title");
            ViewData["BranchId"] = new SelectList(await branchQuery.ToListAsync(), "Id", "Name");
            return Page();
        }

        [BindProperty]
        public NewBattery Battery { get; set; } = default!;

        // To protect from overposting attacks, see https://aka.ms/RazorPagesCRUD
        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
            {
                return Page();
            }

            var dbBattery = _context.NewBattery.Include(b => b.Amper)
                                                .Include(b => b.Brand)
                                                .Include(b => b.Branch)
                .FirstOrDefault(b => b.BranchId == Battery.BranchId &&
                                b.AmperId == Battery.AmperId &&
                                b.BrandId == Battery.BrandId);
            if (dbBattery != null)
            {
                TempData["error"] = "باتری قبلاً ثبت شده است.";
                return await OnGetAsync();
            }
            else
            {
                //    var movement = new Movement
                //    {
                //        MovementType = MovementType.In,
                //        MovementReason = MovementReason.InitialRegistration,
                //        Quantity = Battery.Quantity,
                //        Date = DateTime.Now,
                //        Description = "ثبت اولیه در سیستم توسظ ادمین",
                //        BranchId = Battery.BranchId,
                //        Battery = $"{Battery.Amper.Title} {Battery.Brand.Title}",
                //        Source = MovementSourceOrDestination.Supplier,
                //        Destination = MovementSourceOrDestination.Branch
                //    };


                _context.NewBattery.Add(Battery);
                //_context.Movement.Add(movement);
                await _context.SaveChangesAsync();

                return RedirectToPage("./Index");
            }
        }
    }
}
