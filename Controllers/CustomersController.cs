using BatteryPeykCustomers.Data;
using BatteryPeykCustomers.Dtos;
using BatteryPeykCustomers.Helpers.Enums;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace BatteryPeykCustomers.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CustomersController : Controller
    {
        private readonly ApplicationDbContext _context;

        public CustomersController(ApplicationDbContext context)
        {
            _context = context;
        }

        [HttpGet("{m}")]
        public async Task<ActionResult<CustomerDto>> GetCustomer(string m)
        {
            if (_context.Customer == null)
            {
                return NotFound();
            }
            var customer = await _context.Customer.Include(c => c.Orders).FirstOrDefaultAsync(c => c.Phone == m);

            if (customer == null)
            {
                return NotFound();
            }

            var customerDto = new CustomerDto
            {
                Address = customer.Address,
                Name = customer.Name,
                Phone = customer.Phone
            };

            List<CarDto> carDtos = new List<CarDto>();
            foreach (var order in customer.Orders)
            {
                carDtos.Add(new CarDto
                {
                    Battery = order.Battery?.Battery?.Title,
                    Make = order.Vehicle.Name,
                    Expire = setExpire(order.PurchaseDate, order.Battery.Battery.Guaranty),
                    PurchaseDate = order.PurchaseDate.ToShortDateString(),
                    ReplacementDate = setReplacementDate(order.PurchaseDate, order.Battery.Battery.LifeExpectancy),
                    Status = setStatus(order.PurchaseDate, order.Battery.Battery.Guaranty),
                    BatteryAge = DateTime.Now.Date == order.PurchaseDate.Date ? "0"
                    : DateTime.Today.Subtract(order.PurchaseDate).TotalDays.ToString(),
                    IsBrand = customer.CustomerType == CustomerType.Company,
                    Comment = order.Comments

                });
            }

            customerDto.CarDtos = carDtos;
            return Json(new { data = customerDto });
        }

        private string setExpire(DateTime purchaseDate, int guaranty)
        {
            var expire = purchaseDate.AddMonths(guaranty);
            var expireToDisplay = expire.ToShortDateString();
            return expire > DateTime.Today ?
                "<span class='text-success'>" + expireToDisplay + "</span>" :
            "<span class='text-danger'>" + expireToDisplay + "</span>";
        }

        private string setStatus(DateTime purchaseDate, int lifeExpectancy)
        {
            var replaceDate = purchaseDate.AddMonths(lifeExpectancy);
            var goodDate = replaceDate.AddDays(-30);
            if (DateTime.Today.Date <= goodDate.Date)
            {
                return "<span class='text-success'>سالم</span>";
            }
            else if (DateTime.Today.Date > goodDate && DateTime.Today <= replaceDate.Date)
            {
                return "<span class='text-warning'>سالم(احتیاط)</span>";
            }
            else
            {
                return "<span class= 'text-danger' > در اولین فرصت تعویض شود</span>";
            }
        }

        private string setReplacementDate(DateTime purchaseDate, int lifeExpectancy)
        {
            var replaceDate = purchaseDate.AddMonths(lifeExpectancy);
            var goodDate = replaceDate.AddDays(-30);
            var replaceDateDisplay = replaceDate.ToShortDateString();


            if (DateTime.Today.Date <= goodDate.Date)
            {
                return "<span class='text-success'>" +
                    replaceDateDisplay +
                    "</span>";
            }
            else if (DateTime.Today.Date > goodDate && DateTime.Today <= replaceDate.Date)
            {
                return "<span class='text-warning'>" +
                     replaceDateDisplay +
                    "</span>";
            }
            else
            {
                return "<span class= 'text-danger' >" +
                     replaceDateDisplay +
                    "</span>";
            }
        }
    }
}