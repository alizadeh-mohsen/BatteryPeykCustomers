using BatteryPeykCustomers.Data;
using BatteryPeykCustomers.Model;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace BatteryPeykCustomers.Pages.Admin.Guaranties
{
    public class IndexModel : PageModel
    {
        private readonly ApplicationDbContext _context;

        public IndexModel(ApplicationDbContext context)
        {
            _context = context;
        }

        public IList<Warranty> Guarranty { get; set; } = default!;

        public async Task OnGetAsync()
        {
            var guarantyQuery = _context.Warranty
                .Include(g => g.Battery.Amper)
                .Include(g => g.Battery.Brand).OrderBy(c => c.Id).AsQueryable();
            Guarranty = await guarantyQuery.ToListAsync();
        }
    }
}
