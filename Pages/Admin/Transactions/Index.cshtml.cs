using BatteryPeykCustomers.Data;
using BatteryPeykCustomers.Model;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace BatteryPeykCustomers.Pages.Admin.TransactionPages;

public class IndexModel : PageModel
{
    private readonly ApplicationDbContext _context;

    public IndexModel(ApplicationDbContext context)
    {
        _context = context;
    }

    public IList<Transaction> Transaction { get; set; } = default!;

    public async Task OnGetAsync()
    {
        var query = _context.Transaction.AsNoTracking()
            .Include(t => t.Branch)
            .Include(t => t.BankAccount)
            .Include(t => t.Order)
            .Include(t => t.Counterparty)
            .Include(t => t.Reason)
            .OrderByDescending(t => t.Date)
            .AsQueryable();
        Transaction = await query.ToListAsync();
    }
}
