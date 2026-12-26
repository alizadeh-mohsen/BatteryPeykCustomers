using BatteryPeykCustomers.Data;
using BatteryPeykCustomers.Model;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;


namespace BatteryPeykCustomers.Pages.Admin.WarehouseMovements;

public class CreateModel : PageModel
{
    private readonly ApplicationDbContext _context;

    public CreateModel(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<IActionResult> OnGetAsync()
    {
        PopulateDropdownsAsync();
        return Page();
    }

    [BindProperty]
    public WarehouseMovement WarehouseMovement { get; set; } = default!;

    public async Task<IActionResult> OnPostAsync()
    {
        if (!ModelState.IsValid)
        {
            return Page();
        }

        _context.WarehouseMovement.Add(WarehouseMovement);
        await _context.SaveChangesAsync();

        return RedirectToPage("./Index");
    }

    private async Task PopulateDropdownsAsync()
    {
        var branches = await _context.Branch.OrderBy(b => b.Name).ToListAsync();
        //var counterparties = await _context.Counterparty.OrderBy(c => c.Name).ToListAsync();
        //var reasons = await _context.Reason.OrderBy(r => r.Title).ToListAsync();
        //var bankAccounts = await _context.BankAccount.OrderBy(b => b.Name).ToListAsync();

        ViewData["sourceBranchId"] = new SelectList(branches, "Id", "Name", WarehouseMovement?.SourceBranchId);
        ViewData["destinationBranchId"] = new SelectList(branches, "Id", "Name", WarehouseMovement?.DestinationBranchId);
        //ViewData["CounterpartyId"] = new SelectList(counterparties, "Id", "Name", WarehouseMovement?.CounterpartyId);
        //ViewData["ReasonId"] = new SelectList(reasons, "Id", "Title", WarehouseMovement?.ReasonId);
        //ViewData["BankAccountId"] = new SelectList(bankAccounts, "Id", "Name", WarehouseMovement?.BankAccountId);
    }
}
