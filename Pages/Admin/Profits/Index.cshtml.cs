using BatteryPeykCustomers.Data;
using BatteryPeykCustomers.Model;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace BatteryPeykCustomers.Pages.Admin.Profits
{
    public class IndexModel : PageModel
    {
        [BindProperty(SupportsGet = true)]
        public DateTime? From { get; set; } = DateTime.Today;

        [BindProperty(SupportsGet = true)]
        public DateTime? To { get; set; } = DateTime.Today;

        private readonly ApplicationDbContext _context;

        public IndexModel(ApplicationDbContext context)
        {
            _context = context;
        }

        public IList<Transaction> Profit { get; set; } = default!;

        public async Task<IActionResult> OnGetAsync()
        {
            TimeSpan ts = new TimeSpan(11, 59, 59);

            IQueryable<Transaction> query = _context.Transaction
                 .Where(e => e.TransactionType == Helpers.Enums.TransactionType.Deposit)
                 .Include(e => e.Branch)
                 .Include(e => e.Counterparty)
                 .Include(e => e.Reason)
                 .Include(e => e.BankAccount)
                 .OrderByDescending(c => c.Id);

            //if (From != null && To != null)
            //{
            //    To = To.Value.Date + ts;
            //    query = query.Where(c => c.Date >= From && c.Date <= To);
            //}


            Profit = await query.ToListAsync();
            return Page();
        }
    }
}
