using BatteryPeykCustomers.Data;
using BatteryPeykCustomers.Helpers.Enums;
using BatteryPeykCustomers.Model;
using BatteryPeykCustomers.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;


namespace BatteryPeykCustomers.Pages.Admin.Customers
{

    public class EditModel(ApplicationDbContext context, CustomerNumberService numbers) : PageModel
    {

        [BindProperty]
        public Customer Customer { get; set; } = default!;

        public async Task<IActionResult> OnGetAsync(int? id)
        {
            if (id is null)
            {
                return NotFound();
            }

            var customer = await context.Customer.FirstOrDefaultAsync(m => m.Id == id);
            if (customer is null)
            {
                return NotFound();
            }
            Customer = customer;
            return Page();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
            {
                return Page();
            }

            context.Attach(Customer).State = EntityState.Modified;

            try
            {
                await context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!CustomerExists(Customer.Id))
                {
                    return NotFound();
                }
                else
                {
                    throw;
                }
            }

            return RedirectToPage("./Index");
        }

        private bool CustomerExists(int id)
        {
            return context.Customer.Any(c => c.Id == id);
        }

        public async Task<IActionResult> OnGetNextNumberAsync(
           [FromQuery(Name = "Customer.CustomerType")] CustomerType customerType)
        {
            var next = await numbers.GetNextAsync(customerType);
            return Partial("_CustomerNumber", next);
        }
    }
}
