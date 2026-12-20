using BatteryPeykCustomers.Data;
using BatteryPeykCustomers.Helpers;
using BatteryPeykCustomers.Helpers.Enums;
using BatteryPeykCustomers.Model;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace BatteryPeykCustomers.Pages.Admin.WarehouseMovements;

public class IndexModel(ApplicationDbContext context, IPaginationService<WarehouseMovement> customerService) : PaginationModel

{
    public IList<WarehouseMovement> WarehouseMovement { get; set; } = default!;


    [BindProperty(SupportsGet = true)]
    public DateTime? From { get; set; }

    [BindProperty(SupportsGet = true)]
    public DateTime? To { get; set; }

    [BindProperty(SupportsGet = true)]
    public int? SearchBranchId { get; set; }

    [BindProperty(SupportsGet = true)]
    public BatteryType? SearchBatteryType { get; set; }
    [BindProperty(SupportsGet = true)]
    public MovementType? SearchMovementType { get; set; }

    public SelectList BranchOptions { get; private set; } = null!;
    public IList<Branch> Branches { get; private set; } = default!;


    public async Task OnGetAsync()
    {
        var branches = await context.Branch.AsNoTracking()
            .OrderBy(branch => branch.Name)
            .ToListAsync();
        BranchOptions = new SelectList(branches, "Id", "Name", SearchBranchId);


        var query = context.WarehouseMovement.AsNoTracking()
            .Include(w => w.SourceBranch)
            .Include(w => w.DestinationBranch)
            .AsQueryable();


        if (From.HasValue)
        {
            query = query.Where(w => w.Date.Date >= From);
        }

        if (To.HasValue)
        {
            To = To.Value.Date.AddDays(1);
            query = query.Where(w => w.Date.Date <= To);
        }

        if (SearchBranchId.HasValue)
        {
            query = query.Where(w => w.SourceBranchId == SearchBranchId.Value);
        }

        if (SearchBatteryType.HasValue)
        {
            query = query.Where(w => w.BatteryType == SearchBatteryType.Value);
        }

        if (SearchMovementType.HasValue)
        {
            query = query.Where(w => w.MovementType == SearchMovementType.Value);
        }

        query = query.OrderByDescending(w => w.Date);
        WarehouseMovement = await customerService.GetPaginatedResult(query, CurrentPage, PageSize);

        Branches = await context.Branch.OrderBy(b => b.Name).ToListAsync();
    }

}
