using BatteryPeykCustomers.Data;
using BatteryPeykCustomers.Helpers.Enums;
using BatteryPeykCustomers.Model;
using BatteryPeykCustomers.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;


namespace BatteryPeykCustomers.Pages.Admin.Customers
{

    public class CreateModel(ApplicationDbContext db, CustomerNumberService numbers) : PageModel
    {
        [BindProperty]
        public Customer Customer { get; set; } = default!;

        public async Task OnGetAsync()
        {
            Customer = new Customer
            {
                Name = "",
                Phone = "",
                CustomerType = CustomerType.Individual,
                CustomerNumber = await numbers.GetNextAsync(CustomerType.Individual)
            };
        }

        // HTMX endpoint: GET /Customers/Create?handler=NextNumber&Customer.CustomerType=1
        public async Task<IActionResult> OnGetNextNumberAsync(
            [FromQuery(Name = "Customer.CustomerType")] CustomerType customerType)
        {
            var next = await numbers.GetNextAsync(customerType);
            return Partial("_CustomerNumber", next);
        }

        public async Task<IActionResult> OnPostAsync()
        {
            // Never trust the posted number; recompute on the server

            var customer = await db.Customer.FirstOrDefaultAsync(c => c.CustomerNumber == Customer.CustomerNumber || c.Phone == Customer.Phone);
            if (customer != null)
            {
                TempData["error"] = "مشتری با این شماره یا شماره تلفن قبلاً ثبت شده است.";
                return Page();
            }

            Customer.CustomerNumber = await numbers.GetNextAsync(Customer.CustomerType);
            ModelState.Remove("Customer.CustomerNumber");

            if (!ModelState.IsValid)
                return Page();

            db.Customer.Add(Customer);
            await db.SaveChangesAsync();
            return RedirectToPage("Index");
        }
    }
}
