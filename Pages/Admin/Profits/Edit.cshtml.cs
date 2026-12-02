using BatteryPeykCustomers.Data;
using BatteryPeykCustomers.Model;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace BatteryPeykCustomers.Pages.Admin.Profits;

public class EditModel : PageModel
{
    private readonly ApplicationDbContext _context;

    public EditModel(ApplicationDbContext context)
    {
        _context = context;
    }

    [BindProperty]
    public Transaction Profit { get; set; } = default!;

    public async Task<IActionResult> OnGetAsync(int? id)
    {
        if (id is null)
        {
            return NotFound();
        }

        var expense = await _context.Transaction
             .Include(e => e.Counterparty).Include(e => e.Reason)
            .FirstOrDefaultAsync(m => m.Id == id);
        if (expense is null)
        {
            return NotFound();
        }
        Profit = expense;
        await PopulateDropdownsAsync();
        return Page();
    }

    // To protect from overposting attacks, enable the specific properties you want to bind to.
    // For more details, see https://aka.ms/RazorPagesCRUD.
    public async Task<IActionResult> OnPostAsync()
    {
        if (!ModelState.IsValid)
        {
            await PopulateDropdownsAsync();
            return Page();
        }

        var branch = await _context.Branch.FindAsync((object)Profit.BranchId);
        var counterparty = await _context.Counterparty.FindAsync((object)Profit.CounterpartyId);
        var reason = await _context.Reason.FindAsync((object)Profit.ReasonId);

        if (branch is null)
        {
            ModelState.AddModelError(nameof(Profit.BranchId), "شعبه معتبر انتخاب کنید.");
        }

        if (counterparty is null)
        {
            ModelState.AddModelError(nameof(Profit.CounterpartyId), "طرف حساب معتبر انتخاب کنید.");
        }

        if (reason is null)
        {
            ModelState.AddModelError(nameof(Profit.ReasonId), "دلیل معتبر انتخاب کنید.");
        }

        if (!ModelState.IsValid)
        {
            await PopulateDropdownsAsync();
            return Page();
        }

        Profit.Branch = branch!;
        Profit.Counterparty = counterparty!;
        Profit.Reason = reason!;
        Profit.TransactionType = Helpers.Enums.TransactionType.Withdrawal;
        _context.Attach(Profit).State = EntityState.Modified;

        try
        {
            await _context.SaveChangesAsync();
        }
        catch (DbUpdateConcurrencyException)
        {
            if (!ExpenseExists(Profit.Id))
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

    private async Task PopulateDropdownsAsync()
    {
        var BranchIdes = await _context.Branch.OrderBy(b => b.Name).ToListAsync();
        var counterparties = await _context.Counterparty.OrderBy(c => c.Name).ToListAsync();
        var reasons = await _context.Reason.OrderBy(r => r.Title).ToListAsync();

        ViewData["BranchId"] = new SelectList(BranchIdes, "Id", "Name", Profit?.BranchId);
        ViewData["CounterpartyId"] = new SelectList(counterparties, "Id", "Name", Profit?.CounterpartyId);
        ViewData["ReasonId"] = new SelectList(reasons, "Id", "Title", Profit?.ReasonId);
    }

    private bool ExpenseExists(int id)
    {
        return _context.Transaction.Any((System.Linq.Expressions.Expression<Func<Transaction, bool>>)(e => e.Id == id));
    }
}
