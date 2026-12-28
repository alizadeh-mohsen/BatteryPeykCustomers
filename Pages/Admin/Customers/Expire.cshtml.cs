using BatteryPeykCustomers.Data;
using BatteryPeykCustomers.Helpers;
using BatteryPeykCustomers.Model;
using BatteryPeykCustomers.Model.ViewModel;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace BatteryPeykCustomers.Pages.Admin.Customers
{
    [Authorize]
    public class ExpireModel : PageModel
    {
        private readonly ApplicationDbContext _context;
        private readonly IConfiguration _configuration;

        public ExpireModel(ApplicationDbContext context, IConfiguration configuration)
        {
            _context = context;
            _configuration = configuration;
        }

        public ExpireViewModel vm { get; set; } = default!;

        public async Task OnGetAsync()
        {
            if (_context.Customer != null)
            {
                var resultQuery = _context.Order.Include(c => c.Customer).
                    Where(c => c.ReplaceDate.AddDays(-30) <= DateTime.Today && c.SmsSent == false).OrderBy(c => c.PurchaseDate).Select(
                    c => new Expire
                    {
                        Id = c.Id,
                        CustomerId = c.Customer.Id,
                        Name = c.Customer.Name,
                        Phone = c.Customer.Phone,
                        Make = c.Vehicle.Name,
                        Battery = c.NewBattery.Battery.Title,
                        PurchaseDate = c.PurchaseDate,
                        ReplaceDate = c.ReplaceDate,
                        LifeExpectancy = c.NewBattery.Battery.Brand.LifeExpectancy,
                        Address = c.Customer.Address,
                        Comments = c.Comments,
                        Guaranty = c.NewBattery.Battery.Brand.Warranty,
                        VipLink = "https://batterypeyk.com/vip.html?m=" + c.Customer.Phone


                    });

                var result = await resultQuery.ToListAsync();


                vm = new ExpireViewModel
                {
                    Expires = result,
                    count = result.Count
                };

            }
        }
        public async Task<IActionResult> OnPostAsync()
        {
            try
            {
                var name = Request.Form["name"];
                var phone = Request.Form["phone"];
                var Id = int.Parse(Request.Form["Id"]);
                SmsHelper smsHelper = new SmsHelper(name, phone, _configuration);

                var respone = await smsHelper.SendSms(MessageType.Update);

                if (!respone.IsSuccess)
                {
                    TempData["error"] = respone.Message;
                }
                else
                {
                    var car = await _context.Order.FindAsync(Id);
                    car.SmsSent = true;
                    _context.Update(car);
                    var result = await _context.SaveChangesAsync();

                }
                return RedirectToPage("/Admin/Customers/Expire");
            }
            catch (Exception ex)
            {
                throw;
            }
        }
    }
}
