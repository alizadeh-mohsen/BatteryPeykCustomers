using BatteryPeykCustomers.Data;
using BatteryPeykCustomers.Helpers;
using BatteryPeykCustomers.Model;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace BatteryPeykCustomers.Pages.Admin.Customers
{
    [Authorize]
    public class IndexModel(ApplicationDbContext context, IPaginationService<Customer> paginationService) : PaginationModel
    {

        [BindProperty(SupportsGet = true)]
        public string? SearchCustomerNumberString { get; set; }

        [BindProperty(SupportsGet = true)]
        public string? SearchNameString { get; set; }

        [BindProperty(SupportsGet = true)]
        public string? SearchPhoneString { get; set; }

        [BindProperty(SupportsGet = true)]
        public string? SearchCommentString { get; set; }

        public IList<Customer> Customers { get; set; } = default!;

        public async Task OnGetAsync()
        {
            var query = context.Customer.OrderByDescending(c => c.Id).AsQueryable().AsNoTracking();

            if (!string.IsNullOrEmpty(SearchNameString))
                query = query.Where(c => c.Name.Contains(SearchNameString));
            if (!string.IsNullOrEmpty(SearchCustomerNumberString))
                query = query.Where(c => c.CustomerNumber.ToString().Contains(SearchCustomerNumberString));
            if (!string.IsNullOrEmpty(SearchPhoneString))
                query = query.Where(c => c.Phone.Contains(SearchPhoneString));
            if (!string.IsNullOrEmpty(SearchCommentString))
                query = query.Include(c => c.Orders).Where(c => c.Orders.Any(c => c.Comments.Contains(SearchCommentString)));

            Customers = await paginationService.GetPaginatedResult(query, CurrentPage, PageSize);
            Count = await paginationService.GetCount(query);
        }

    }
}
