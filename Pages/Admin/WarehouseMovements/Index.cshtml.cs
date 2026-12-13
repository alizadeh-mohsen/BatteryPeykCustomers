using BatteryPeykCustomers.Data;
using BatteryPeykCustomers.Helpers.Enums;
using BatteryPeykCustomers.Model;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace BatteryPeykCustomers.Pages.Admin.WarehouseMovements;

public class IndexModel : PageModel
{
    private readonly ApplicationDbContext _context;

    public IndexModel(ApplicationDbContext context)
    {
        _context = context;
    }

    public IList<WarehouseMovement> WarehouseMovement { get; set; } = default!;


    [BindProperty(SupportsGet = true)]
    public DateTime? From { get; set; }

    [BindProperty(SupportsGet = true)]
    public DateTime? To { get; set; }

    [BindProperty(SupportsGet = true)]
    public int? SearchBranchId { get; set; }

    [BindProperty(SupportsGet = true)]
    public BatteryType? SearchBatteryType { get; set; }

    public SelectList BranchOptions { get; private set; } = null!;
    public IList<Branch> Branches { get; private set; } = default!;


    public async Task OnGetAsync()
    {
        var branches = await _context.Branch.AsNoTracking()
            .OrderBy(branch => branch.Name)
            .ToListAsync();
        BranchOptions = new SelectList(branches, "Id", "Name", SearchBranchId);


        var query = _context.WarehouseMovement.AsNoTracking()
            .Include(w => w.SourceBranch)
            .AsQueryable();




        if (From.HasValue)
        {
            query = query.Where(w => w.Date.Date >= From);
        }

        if (To.HasValue)
        {

            TimeSpan ts = new TimeSpan(11, 59, 59);
            To = To.Value.Date + ts; query = query.Where(w => w.Date.Date <= To);


        }

        if (SearchBranchId.HasValue)
        {
            query = query.Where(w => w.SourceBranchId == SearchBranchId.Value);
        }

        if (SearchBatteryType.HasValue)
        {
            query = query.Where(w => w.BatteryType == SearchBatteryType.Value);
        }

        query = query.OrderByDescending(w => w.Date);
        WarehouseMovement = await query.ToListAsync();

        Branches = await _context.Branch.OrderBy(b => b.Name).ToListAsync();
    }

}
