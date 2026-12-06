using BatteryPeykCustomers.Data;
using BatteryPeykCustomers.Helpers;
using BatteryPeykCustomers.Helpers.Enums;
using BatteryPeykCustomers.Model;
using BatteryPeykCustomers.Model.ViewModel;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace BatteryPeykCustomers.Pages.Admin.Customers
{
    [Authorize]
    public class OrdersModel : PageModel
    {

        private readonly ApplicationDbContext _context;
        private readonly IConfiguration _configuration;

        [BindProperty]
        public CustomerViewModel vm { get; set; } = default!;

        [BindProperty]
        public int? CustomerId { get; set; }

        [BindProperty]
        public int? CarId { get; set; }

        public OrdersModel(ApplicationDbContext context, IConfiguration configuration)
        {
            _context = context;
            _configuration = configuration;
        }


        public async Task<IActionResult> OnGetAsync(int? customerId)
        {
            if (customerId != null)
            {
                CustomerId = customerId;
                var customer = await _context.Customer
                            .FindAsync(customerId);

                if (customer != null)
                {
                    vm = new CustomerViewModel
                    {
                        //Address = customer.Address,
                        Phone = customer.Phone,
                        Name = customer.Name,
                        IsCompany = customer.CustomerType == CustomerType.Company,
                        CustomerNumber = customer.CustomerNumber
                    };
                }
            }

            await PopulateData(vm.IsCompany);
            return Page();
        }

        private async Task PopulateData(bool isCompany)
        {
            var batteryBrandsQuery = _context.Battery.OrderBy(c => c.Title) as IQueryable<Battery>;
            var vehiclesQuery = _context.Vehicle.Where(c => c.OwnerType == (isCompany ? CustomerType.Company : CustomerType.Individual)).OrderBy(c => c.Name) as IQueryable<Vehicle>;
            //var ampersQuery = _context.Amper.OrderBy(c => c.Amperage) as IQueryable<Amper>;
            var branchesQuery = _context.Branch.OrderBy(c => c.Name) as IQueryable<Branch>;
            var staffQuery = _context.Employee.Where(c => c.EmployeeType == EmployeeType.Delivery).OrderBy(c => c.Name) as IQueryable<Employee>;
            var bankAccountsQuery = _context.BankAccount.OrderBy(c => c.Name) as IQueryable<BankAccount>;


            var batteryBrands = await batteryBrandsQuery.ToListAsync();
            var vehicles = await vehiclesQuery.ToListAsync();
            //var ampers = await ampersQuery.ToListAsync();
            var branches = await branchesQuery.ToListAsync();
            var staff = await staffQuery.ToListAsync();
            var bankAccounts = await bankAccountsQuery.ToListAsync();


            ViewData["Batteries"] = new SelectList(batteryBrands, "Id", "Title");
            ViewData["Vehicles"] = new SelectList(vehicles, "Id", "Name");
            //ViewData["Ampers"] = new SelectList(ampers, "Id", "Title");
            ViewData["Branches"] = new SelectList(branches, "Id", "Name");
            ViewData["Staff"] = new SelectList(staff, "Id", "Name");
            ViewData["BankAccounts"] = new SelectList(bankAccounts, "Id", "Name");

        }

        public async Task<IActionResult> OnPostAsync()
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    await PopulateData(vm.IsCompany); return Page();
                }

                #region NewBatterySold

                var selectedBatteryBrand = await _context.Battery.FindAsync(vm.NewBatteryId);
                var selectedVehicle = await _context.Vehicle.FindAsync(vm.VehicleId);
                //var selectedAmper = await _context.Amper.FindAsync(vm.AmperId);
                var selectedBranches = await _context.Branch.FindAsync(vm.BranchId);
                var selectedStaff = await _context.Employee.FindAsync(vm.DeliveryStaffId);
                var selectedBankAccount = await _context.BankAccount.FindAsync(vm.BankAccountId);

                //NewOrder
                var lastOrder = await _context.Order.OrderByDescending(x => x.Id).FirstOrDefaultAsync();

                var order = new Order
                {
                    BatteryId = vm.NewBatteryId.Value,
                    VehicleId = vm.VehicleId.Value,
                    PurchaseDate = DateTime.Now,
                    ReplaceDate = DateTime.Today.AddMonths(vm.LifeExpectancy),
                    Comments = vm.Comments,
                    CustomerId = CustomerId ?? 0,
                    DeliveryStaffId = vm.DeliveryStaffId,
                    InvoiceNumber = lastOrder?.InvoiceNumber + 1 ?? 1
                };

                var reason = await _context.Reason.FirstOrDefaultAsync(x => x.Code == "Battery_Sale");
                var transaction = new Transaction
                {
                    Amount = vm.Profit,
                    BankAccountId = vm.BankAccountId,
                    TransactionType = TransactionType.Deposit,
                    BranchId = vm.BranchId,
                    Order = order,
                    ReasonId = reason?.Id ?? 0,
                    Description = "فروش باتری"
                };



                var battery = await _context.NewBattery
                    .FirstOrDefaultAsync(x => x.BatteryId == vm.NewBatteryId);

                battery?.Quantity -= 1;

                var usedbatteryDb = await _context.ReferbishedBattery
                    .FirstOrDefaultAsync(x => x.BatteryType == vm.UsedBatteryCategory && x.BranchId == vm.BranchId);

                var usedbattery = new UsedBattery
                {
                    BatteryType = vm.UsedBatteryCategory,
                    BranchId = vm.BranchId,
                    Quantity = 1 + (usedbatteryDb?.Quantity ?? 0),
                };


                var delivery = new Delivery
                {
                    Order = order,
                    DeliveryStaffId = vm.DeliveryStaffId,
                    DeliveryDate = DateTime.Now,
                    Overtime = vm.Overtime
                };


                var movement = new WarehouseMovement
                {
                    BranchId = vm.BranchId,
                    Quantity = 1,
                    MovementType = MovementType.Out,
                    BatteryCategory = vm.UsedBatteryCategory,
                    Date = DateTime.Now,
                    Description = "فروش باتری",
                    MovementReason = MovementReason.Sale,
                    Source = MovementSourceOrDestination.Branch,
                    Destination = MovementSourceOrDestination.Customer
                };





                await _context.SaveChangesAsync();
                await _context.SaveChangesAsync();
                #endregion

                //}

                //var count = _context.Customer.Count();
                //if (count % 100 == 0)
                //    TempData["success"] = $" ای ول به ولت وولی به وولت زنبور نزنه یه وری به دولت. سلطان مشتری هات شد " +
                //        $"{count} " +
                //        $"تا.";
                //else
                //    TempData["success"] = "با موفقیت ثبت شد";



                SmsHelper smsHelper = new SmsHelper(vm.Name, vm.Phone, _configuration);
                var respone = await smsHelper.SendSms(MessageType.Welcome);
                if (!respone.IsSuccess)
                {
                    TempData["error"] = respone.Message;
                }

                return RedirectToPage("./Index");
            }
            catch (Exception ex)
            {
                TempData["error"] = ex.Message + ex.InnerException?.Message;
                return await OnGetAsync(CustomerId);
            }
        }

        public async Task<JsonResult> OnGetCompanyAsync(int companyId)
        {
            var battery = await _context.Battery.FirstOrDefaultAsync(c => c.Id == companyId);
            return new JsonResult(battery);
        }
        public async Task<JsonResult> OnGetQuantityAsync(int companyId, int amperId)
        {
            var battery = await _context.Battery
                .FirstOrDefaultAsync(c => c.BrandId == companyId && c.AmperId == amperId);
            return new JsonResult(battery);
        }

        public async Task<JsonResult> OnGetPhoneNoAsync(string phoneNo)
        {
            var customer = await _context.Customer.FirstOrDefaultAsync(c => c.Phone == phoneNo);
            return new JsonResult(customer);
        }
    }
}
