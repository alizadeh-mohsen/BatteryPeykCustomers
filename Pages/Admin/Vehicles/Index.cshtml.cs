using BatteryPeykCustomers.Data;
using BatteryPeykCustomers.Helpers;
using BatteryPeykCustomers.Helpers.Enums;
using BatteryPeykCustomers.Model;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace BatteryPeykCustomers.Pages.Admin.Vehicles
{
    public class IndexModel(ApplicationDbContext context, IPaginationService<Vehicle> paginationService) : PaginationModel

    {
        [BindProperty(SupportsGet = true)]
        public string? SearchNameString { get; set; }

        [BindProperty(SupportsGet = true)]
        public string? SearchOwnerTypeString { get; set; }


        public IList<Vehicle> Vehicle { get; set; } = default!;

        public async Task OnGetAsync()
        {
            IQueryable<Vehicle> query = context.Vehicle
                .AsNoTracking()
                .OrderBy(v => v.Id);

            if (!string.IsNullOrWhiteSpace(SearchNameString))
                query = query.Where(v => v.Name.Contains(SearchNameString));

            if (!string.IsNullOrWhiteSpace(SearchOwnerTypeString)
                && Enum.TryParse<CustomerType>(SearchOwnerTypeString, true, out var ownerType))
            {
                query = query.Where(v => v.OwnerType == ownerType);
            }

            Count = await paginationService.GetCount(query);
            Vehicle = await paginationService.GetPaginatedResult(query, CurrentPage, PageSize);
        }
    }
}
