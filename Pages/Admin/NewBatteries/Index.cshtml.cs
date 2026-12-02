using BatteryPeykCustomers.Data;
using BatteryPeykCustomers.Model;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace BatteryPeykCustomers.Pages.Admin.NewBatteries
{
    public class IndexModel : PageModel
    {
        private readonly ApplicationDbContext _context;

        public IndexModel(ApplicationDbContext context)
        {
            _context = context;
        }

        public IList<NewBattery> Battery { get; set; } = default;


        public SelectList BrandList { get; set; }
        public SelectList AmperList { get; set; }
        public SelectList BranchList { get; set; }

        [BindProperty(SupportsGet = true)]
        public string SelectedBrand { get; set; }

        [BindProperty(SupportsGet = true)]
        public string SelectedAmper { get; set; }

        [BindProperty(SupportsGet = true)]
        public string SelectedBranch { get; set; }

        [BindProperty(SupportsGet = true)]
        public string Total { get; set; }

        //[BindProperty(SupportsGet = true)]
        //public bool HideZeroQuantity { get; set; } = false;


        public async Task OnGetAsync()
        {
            var amperQuery = _context.Amper.OrderBy(c => c.Amperage) as IQueryable<Amper>;
            var titleQuery = _context.Brand.OrderBy(c => c.Title) as IQueryable<Brand>;
            var branchQuery = _context.Branch.OrderBy(c => c.Name) as IQueryable<Branch>;

            AmperList = new SelectList(await amperQuery.ToListAsync(), "Id", "Title");
            BrandList = new SelectList(await titleQuery.ToListAsync(), "Id", "Title");
            BranchList = new SelectList(await branchQuery.ToListAsync(), "Id", "Name");

            Total = (await _context.NewBattery.SumAsync(b => b.Quantity)).ToString();

            IQueryable<NewBattery> result = _context.NewBattery
                            .Include(b => b.Amper)
                            .Include(b => b.Brand)
                            .Include(b => b.Branch)
                            .OrderBy(c => c.Quantity).ThenBy(c => c.Brand.Title);

            if (!string.IsNullOrEmpty(SelectedBrand))
                result = result.Where(t => t.BrandId == int.Parse(SelectedBrand));

            if (!string.IsNullOrEmpty(SelectedAmper))
                result = result.Where(t => t.AmperId == int.Parse(SelectedAmper));

            if (!string.IsNullOrEmpty(SelectedBranch))
                result = result.Where(t => t.BranchId == int.Parse(SelectedBranch));

            //if (HideZeroQuantity)
            //    result = result.Where(t => t.Quantity > 0);

            Battery = await result.ToListAsync();
        }
    }
}
