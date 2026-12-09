using BatteryPeykCustomers.Data;
using BatteryPeykCustomers.Model;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace BatteryPeykCustomers.Pages.Admin.Customers
{
    [Authorize]
    public class IndexModel(ApplicationDbContext context, IPaginationService<Customer> customerService) : PageModel
    {

        [BindProperty(SupportsGet = true)]
        public int CurrentPage { get; set; } = 1;
        public int Count { get; set; }
        public int PageSize { get; set; } = 5;

        public int TotalPages => (int)Math.Ceiling(decimal.Divide(Count, PageSize));

        public bool ShowPrevious => CurrentPage > 1;
        public bool ShowNext => CurrentPage < TotalPages;
        public bool ShowFirst => CurrentPage != 1;
        public bool ShowLast => CurrentPage != TotalPages;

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
            if (!string.IsNullOrEmpty(SearchPhoneString))
                query = query.Where(c => c.Phone.Contains(SearchPhoneString));
            if (!string.IsNullOrEmpty(SearchCommentString))
                query = query.Include(c => c.Orders).Where(c => c.Orders.Any(c => c.Comments.Contains(SearchCommentString)));

            Customers = await customerService.GetPaginatedResult(query, CurrentPage, PageSize);
            Count = await customerService.GetCount(query);
        }

    }
}
