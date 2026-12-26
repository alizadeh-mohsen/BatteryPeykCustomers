using BatteryPeykCustomers.Data;
using BatteryPeykCustomers.Model;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace BatteryPeykCustomers.Pages.Admin.Guaranties
{
    public class DeleteModel : PageModel
    {
        private readonly ApplicationDbContext _context;

        public DeleteModel(BatteryPeykCustomers.Data.ApplicationDbContext context)
        {
            _context = context;
        }

        [BindProperty]
        public Warranty Guarranty { get; set; } = default!;

        [BindProperty]
        public string DeleteType { get; set; } = default!;

        public async Task<IActionResult> OnGetAsync(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var guarranty = await _context.Warranty
                .FirstOrDefaultAsync(m => m.Id == id);
            if (guarranty == null)
            {
                return NotFound();
            }
            Guarranty = guarranty;
            ViewData["AmperId"] = new SelectList(_context.Amper.OrderBy(c => c.Amperage), "Id", "Title");
            ViewData["CompanyId"] = new SelectList(_context.Brand.OrderBy(c => c.Title), "Id", "Title");
            return Page();
        }




        public async Task<IActionResult> OnPostAsync(int? id)
        {

            var battery = await _context.Battery
                .Include(c => c.Brand)
                .Include(c => c.Amper)
                .FirstOrDefaultAsync(c => c.AmperId == Guarranty.Battery.AmperId && c.BrandId == Guarranty.Battery.BrandId);
            if (battery == null)
            {
                var message = ("باتری انتخاب شده در انبار موجود نیست. ابتدا باتری مورد نظر را به انبار اضافه کنید");
                TempData["error"] = message;

                return await OnGetAsync(id);
            }

            var desc = battery.Brand.Title + " " + battery.Amper.Title;
            if (DeleteType == "cash")
            {

                var credit = new Credit
                {
                    Amount = Guarranty.Amount,
                    Date = DateTime.Today,
                    Description = "تسویه نقدی گارانتی " + desc
                };
                _context.Credit.Add(credit);
                var message = $" به اعتبار خریداضافه شد {Guarranty.Amount}";
                TempData["success"] = message;
            }
            else if (DeleteType == "battery")
            {
                //todo
                //battery.Quantity += 1;

                var message = $"به موجودی {desc}  در انبار یک عدد اضافه شد";
                TempData["success"] = message;

            }

            var guaranty = await _context.Warranty.FindAsync(id);
            if (guaranty != null)
            {
                Guarranty = guaranty;
                _context.Warranty.Remove(Guarranty);
            }

            await _context.SaveChangesAsync();

            if (DeleteType == "battery")
                return RedirectToPage("./Index");
            else
                return RedirectToPage("/Admin/Credits/Index");

        }
    }
}
