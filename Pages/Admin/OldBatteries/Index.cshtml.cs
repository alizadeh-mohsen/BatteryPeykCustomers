using BatteryPeykCustomers.Data;
using BatteryPeykCustomers.Helpers.Enums;
using BatteryPeykCustomers.Model;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace BatteryPeykCustomers.Pages.Admin.OldBatteries;

public class IndexModel : PageModel
{
    [BindProperty]
    public Dictionary<string, int> Summary { get; set; } = new Dictionary<string, int>();

    [BindProperty(SupportsGet = true)]
    public int? SearchBranchId { get; set; }

    [BindProperty(SupportsGet = true)]
    public BatteryCategory? SearchBatteryType { get; set; }

    public SelectList BranchOptions { get; private set; } = null!;

    private readonly ApplicationDbContext _context;

    public IndexModel(ApplicationDbContext context)
    {
        _context = context;
    }

    public IList<OldBattery> OldBattery { get; set; } = default!;

    public async Task OnGetAsync()
    {
        var branches = await _context.Branch.AsNoTracking()
            .OrderBy(branch => branch.Name)
            .ToListAsync();
        BranchOptions = new SelectList(branches, "Id", "Name", SearchBranchId);

        var query = _context.OldBattery.AsNoTracking()
            .Include(o => o.Branch)
            .AsQueryable();
        if (SearchBranchId.HasValue)
        {
            query = query.Where(o => o.BranchId == SearchBranchId.Value);
        }
        if (SearchBatteryType.HasValue)
        {
            query = query.Where(o => o.BatteryCategory == SearchBatteryType.Value);
        }

        OldBattery = await query
            .OrderBy(o => o.BranchId).ThenBy(o => o.Amperage)
            .ToListAsync();



        //foreach (var item in OldBattery)
        //{
        //    if (Summary.ContainsKey(item.Branch.Name))
        //    {
        //        Summary[item.Branch.Name] += item.Amperage;
        //    }
        //    else
        //    {
        //        Summary[item.Branch.Name] = item.Amperage;
        //    }
        //}


    }
}
