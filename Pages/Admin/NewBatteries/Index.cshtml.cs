using BatteryPeykCustomers.Data;
using BatteryPeykCustomers.Helpers;
using BatteryPeykCustomers.Model;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace BatteryPeykCustomers.Pages.Admin.NewBatteries
{
    public class IndexModel(ApplicationDbContext context, IPaginationService<NewBattery> paginationService) : PaginationModel

    {
        public IList<NewBattery> Battery { get; set; } = default;

        public SelectList BatteryList { get; set; }
        public SelectList BranchList { get; set; }

        [BindProperty(SupportsGet = true)]
        public string SelectedBattery { get; set; }

        [BindProperty(SupportsGet = true)]
        public string SelectedBranch { get; set; }

        [BindProperty(SupportsGet = true)]
        public string Total { get; set; }

        //[BindProperty(SupportsGet = true)]
        //public bool HideZeroQuantity { get; set; } = false;


        public async Task OnGetAsync()
        {

            var batteryQuery = context.Battery
                .OrderBy(b => b.Brand!.Title)
                .ThenBy(b => b.Amper!.Title);

            var branchQuery = context.Branch.OrderBy(c => c.Name) as IQueryable<Branch>;

            BatteryList = new SelectList(await batteryQuery.ToListAsync(), "Id", "Title");
            BranchList = new SelectList(await branchQuery.ToListAsync(), "Id", "Name");

            Total = (await context.NewBattery.SumAsync(b => b.Quantity)).ToString();

            IQueryable<NewBattery> result = context.NewBattery
                .Where(c => c.Quantity > 0)
                            .Include(b => b.Battery)
                            .Include(b => b.Branch)
                            .OrderBy(c => c.Quantity)
                            .ThenBy(c => c.Battery.Title);

            if (!string.IsNullOrEmpty(SelectedBattery))
                result = result.Where(t => t.BatteryId == int.Parse(SelectedBattery));

            if (!string.IsNullOrEmpty(SelectedBranch))
                result = result.Where(t => t.BranchId == int.Parse(SelectedBranch));

            //if (HideZeroQuantity)
            //    result = result.Where(t => t.Quantity > 0);

            Count = await paginationService.GetCount(result);
            Battery = await paginationService.GetPaginatedResult(result, CurrentPage, PageSize);
        }
    }
}
