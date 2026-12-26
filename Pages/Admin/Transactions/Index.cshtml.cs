using BatteryPeykCustomers.Data;
using BatteryPeykCustomers.Helpers;
using BatteryPeykCustomers.Helpers.Enums;
using BatteryPeykCustomers.Model;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace BatteryPeykCustomers.Pages.Admin.TransactionPages;

public class IndexModel : PaginationModel
{
    private readonly ApplicationDbContext _context;

    public IndexModel(ApplicationDbContext context)
    {
        _context = context;
    }

    public IList<Transaction> Transaction { get; set; } = default!;

    [BindProperty(SupportsGet = true)]
    public DateTime? From { get; set; }

    [BindProperty(SupportsGet = true)]
    public DateTime? To { get; set; }

    [BindProperty(SupportsGet = true)]
    public TransactionType? SearchTransactionType { get; set; }

    [BindProperty(SupportsGet = true)]
    public int? SearchBranchId { get; set; }

    [BindProperty(SupportsGet = true)]
    public int? SearchBankAccountId { get; set; }

    public SelectList BranchOptions { get; private set; } = default!;
    public SelectList BankAccountOptions { get; private set; } = default!;

    public async Task OnGetAsync()
    {
        BranchOptions = new SelectList(
            await _context.Branch.AsNoTracking().OrderBy(branch => branch.Name).ToListAsync(),
            "Id", "Name", SearchBranchId);
        BankAccountOptions = new SelectList(
            await _context.BankAccount.AsNoTracking().OrderBy(account => account.Name).ToListAsync(),
            "Id", "Name", SearchBankAccountId);

        var query = _context.Transaction.AsNoTracking()
            .Include(t => t.Branch)
            .Include(t => t.BankAccount)
            .Include(t => t.Order)
            //.Include(t => t.Counterparty)
            //.Include(t => t.Reason)
            .AsQueryable();

        if (From.HasValue)
        {
            var from = From.Value.Date;
            query = query.Where(transaction => transaction.Date >= from);
        }

        if (To.HasValue)
        {
            var toExclusive = To.Value.Date.AddDays(1);
            query = query.Where(transaction => transaction.Date < toExclusive);
        }

        if (SearchTransactionType.HasValue)
        {
            query = query.Where(transaction => transaction.TransactionType == SearchTransactionType.Value);
        }

        if (SearchBranchId.HasValue)
        {
            query = query.Where(transaction => transaction.BranchId == SearchBranchId.Value);
        }

        if (SearchBankAccountId.HasValue)
        {
            query = query.Where(transaction => transaction.BankAccountId == SearchBankAccountId.Value);
        }

        Transaction = await query.OrderByDescending(transaction => transaction.Date).ToListAsync();
    }
}
