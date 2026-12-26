using BatteryPeykCustomers.Data;
using BatteryPeykCustomers.Model;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
namespace BatteryPeykCustomers.Pages.Admin.Profits
{
    public class DeleteModel : PageModel
    {
        private readonly ApplicationDbContext _context;

        public DeleteModel(ApplicationDbContext context)
        {
            _context = context;
        }

        [BindProperty]
        public Profit Profit { get; set; } = default!;

        public async Task<IActionResult> OnGetAsync(int? id)
        {
            if (id is null)
            {
                return NotFound();
            }

            var expense = await _context.Profit
                .Include(e => e.Branch)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (expense is null)
            {
                return NotFound();
            }
            else
            {
                Profit = expense;
            }

            return Page();
        }

        public async Task<IActionResult> OnPostAsync(int? id)
        {
            if (id is null)
            {
                return NotFound();
            }

            var expense = await _context.Profit.FindAsync(id);
            if (expense != null)
            {
                Profit = expense;
                _context.Profit.Remove(Profit);
                await _context.SaveChangesAsync();
            }

            return RedirectToPage("./Index");
        }
    }
}