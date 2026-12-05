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

                //if (!vm.Phone.StartsWith("0"))
                //{
                //    ModelState.AddModelError("vm.Phone", "شماره موبایل باید با 0 شروع شود");
                //    return await OnGetAsync(CustomerId);
                //}
                //if (vm.Phone.Length != 11)
                //{
                //    ModelState.AddModelError("vm.Phone", "تعداد اعداد شماره موبایل باید 11 تا باشد");
                //    return await OnGetAsync(CustomerId);
                //}

                //var existingCustomer = await _context.Customer.FirstOrDefaultAsync(x => x.Phone == vm.Phone);
                //if (existingCustomer != null && CustomerId == null)
                //{
                //    ModelState.AddModelError("vm.Phone", "مشتری مورد نظر عضو باشگاه مشتریان است. بعد از جستجو و پیدا کردن مشتری از منوی ماشین ها اقدام کنید");
                //    return await OnGetAsync(CustomerId);
                //}

                var selectedBatteryBrand = await _context.Battery.FindAsync(vm.BatteryId);
                var selectedVehicle = await _context.Vehicle.FindAsync(vm.VehicleId);
                //var selectedAmper = await _context.Amper.FindAsync(vm.AmperId);
                var selectedBranches = await _context.Branch.FindAsync(vm.BranchId);
                var selectedStaff = await _context.Employee.FindAsync(vm.DeliveryStaffId);
                var selectedBankAccount = await _context.BankAccount.FindAsync(vm.BankAccountId);


                //string stockEnabled = _configuration["StockEnabled"];
                //if (!string.IsNullOrWhiteSpace(stockEnabled) && bool.Parse(stockEnabled) == true)
                //{
                var battery = await _context.NewBattery
                    .FirstOrDefaultAsync(x => x.BatteryId == vm.BatteryId);
                var used = await _context.Used.FirstOrDefaultAsync();

                if (battery == null)
                {
                    ModelState.AddModelError("vm.BatteryId", "باتری انتخاب شده در انبار ثبت نشده. ابتدا باتری مورد نظر را به انبار اضافه کنید");
                    return await OnGetAsync(CustomerId);
                }
                battery.Quantity -= 1;



                if (vm.GuarrantyCustomer)
                {
                    var guarranty = new Warranty
                    {
                        //AmperId = vm.AmperId.Value,
                        BatteryId = vm.BatteryId.Value
                    };
                    _context.Warranty.Add(guarranty);
                }

                var message = $"موجودی انبار " +
                       $"{battery.Battery.Title} {battery.Battery.Amper.Title} : {battery.Quantity}" +
                       $" عدد";

                if (battery?.Quantity <= battery?.AlertQuantity)
                    TempData["error"] = message;
                else
                    TempData["success"] = message;

                var desc = selectedBatteryBrand?.Title + " " + selectedBatteryBrand?.Title;

                Customer? customer = null;
                var usedBattery = vm.HasUsed ? vm.UsedBatteryBrand + " " + vm.UsedBatteryAmper :
                    "بدون داغی";
                if (CustomerId == null)
                {
                    var Orders = new List<Order> { new()
                {
                    Battery = null,
                    BatteryId = vm.Warranty,
                    PurchaseDate = DateTime.Today,
                    ReplaceDate = DateTime.Today.AddMonths(vm.LifeExpectancy),
                    Comments = vm.Comments,
                    VehicleId = (int)vm.VehicleId,
                    //UsedBattery = usedBattery

                }
                    };
                    //customer = new()
                    //{
                    //    CustomerNumber = vm.CustomerNumber,
                    //    Address = vm.Address,
                    //    Name = vm.Name,
                    //    Phone = vm.Phone,
                    //    //IsCompany = false,
                    //    Orders = Orders,
                    //};
                    //_context.Customer.Add(customer);

                }
                else //always add new car to keep the history
                {
                    var car = new Order()
                    {


                        Battery = null,
                        //Guaranty = vm.Warranty,
                        //Make = selectedVehicle?.Name,
                        //LifeExpectancy = vm.LifeExpectancy,
                        PurchaseDate = DateTime.Today,
                        ReplaceDate = DateTime.Today.AddMonths(vm.LifeExpectancy),
                        Comments = vm.Comments,
                        CustomerId = (int)CustomerId,
                        Sms = 0,
                        //VehicleId = vm.VehicleId,
                        //UsedBattery = usedBattery
                    };

                    _context.Order.Add(car);

                    //customer = await _context.Customer.FindAsync(CustomerId);
                    //customer.Address = vm.Address;
                    //customer.Name = vm.Name;
                    //_context.Attach(customer).State = EntityState.Modified;
                }

                var profit = new Transaction
                {
                    OrderId = customer.Orders.Last().Id,
                    Amount = vm.Profit,
                    TransactionType = TransactionType.Deposit,
                    BankAccountId = vm.BankAccountId,
                    //CounterpartyId = selectedStaff?.Id ?? 0,
                    //ReasonId = 1, //سود فروش
                    Description = desc
                };

                _context.Transaction.Add(profit);


                await _context.SaveChangesAsync();

                if (vm.HasUsed)
                {
                    if (used == null)
                    {
                        used = new Used
                        {
                            Quantity = 1,
                            Amperage = vm.UsedBatteryAmper
                        };
                        _context.Used.Add(used);
                    }
                    else
                    {
                        used.Quantity += 1;
                        used.Amperage += vm.UsedBatteryAmper;
                    }

                    var usedHistory = new UsedHistory
                    {
                        Amper = vm.UsedBatteryAmper,
                        Brand = vm.UsedBatteryBrand,
                        CustomerId = CustomerId != null ? CustomerId.Value : customer.Id,
                        Date = DateTime.Now
                    };
                    _context.UsedHistory.Add(usedHistory);
                }

                await _context.SaveChangesAsync();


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
