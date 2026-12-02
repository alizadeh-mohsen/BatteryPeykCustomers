using BatteryPeykCustomers.Data;
using BatteryPeykCustomers.Model;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace BatteryPeykCustomers.Pages.Admin.NewBatteries
{
    public class DetailsModel : PageModel
    {
        private readonly ApplicationDbContext _context;

        public DetailsModel(ApplicationDbContext context)
        {
            _context = context;
        }

        public NewBattery Battery { get; set; } = default!;

        public async Task<IActionResult> OnGetAsync(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var battery = await _context.NewBattery.Include(b => b.Brand).Include(b => b.Branch)
                .Include(b => b.Amper).FirstOrDefaultAsync(m => m.Id == id);
            if (battery == null)
            {
                return NotFound();
            }
            else
            {
                Battery = battery;
            }
            return Page();
        }
    }
}
