using BatteryPeykCustomers.Data;
using BatteryPeykCustomers.Helpers.Enums;
using BatteryPeykCustomers.Model;
using BatteryPeykCustomers.Model.ViewModel;
using BatteryPeykCustomers.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace BatteryPeykCustomers.Pages.Admin.Customers
{
    [Authorize]
    public class OrdersModel(ApplicationDbContext context, IConfiguration configuration, BatteryQuantityService service) : PageModel
    {



        [BindProperty]
        public CustomerViewModel vm { get; set; } = default!;

        [BindProperty]
        public int? CustomerId { get; set; }

        [BindProperty]
        public int? CarId { get; set; }




        public async Task<IActionResult> OnGetAsync(int? customerId)
        {
            if (customerId == null)
            {
                {
                    TempData["error"] = "مشتری یافت نشد";

                    return RedirectToPage("./Index");
                }
            }


            var customer = await context.Customer
                        .FindAsync(customerId);

            vm ??= new CustomerViewModel();

            if (customer == null)
            {
                TempData["error"] = "مشتری یافت نشد";

                return RedirectToPage("./Index");
            }

            CustomerId = customer.Id;
            vm = new CustomerViewModel
            {
                //Address = customer.Address,
                Phone = customer.Phone,
                Name = customer.Name,
                IsCompany = customer.CustomerType == CustomerType.Company,
            };

            await PopulateData(vm.IsCompany);
            return Page();
        }

        private async Task PopulateData(bool isCompany)
        {
            var batteryBrandsQuery = context.Battery.OrderBy(c => c.Title) as IQueryable<Battery>;
            var vehiclesQuery = context.Vehicle
                .Where(c => c.OwnerType == (isCompany ? CustomerType.Company : CustomerType.Individual))

                .OrderBy(c => c.Name) as IQueryable<Vehicle>;
            //var ampersQuery = context.Amper.OrderBy(c => c.Amperage) as IQueryable<Amper>;
            var branchesQuery = context.Branch.OrderBy(c => c.Name) as IQueryable<Branch>;
            var staffQuery = context.DeliveryStaff.OrderBy(c => c.Name) as IQueryable<DeliveryStaff>;
            //var bankAccountsQuery = context.BankAccount.OrderByDescending(c => c.IsDefault == true) as IQueryable<BankAccount>;


            var batteryBrands = await batteryBrandsQuery.ToListAsync();
            var vehicles = await vehiclesQuery.ToListAsync();
            //var ampers = await ampersQuery.ToListAsync();
            var branches = await branchesQuery.ToListAsync();
            var staff = await staffQuery.ToListAsync();
            //var bankAccounts = await bankAccountsQuery.ToListAsync();


            ViewData["Batteries"] = new SelectList(batteryBrands, "Id", "Title");
            ViewData["Vehicles"] = new SelectList(vehicles, "Id", "Name");
            //ViewData["Ampers"] = new SelectList(ampers, "Id", "Title");
            ViewData["Branches"] = new SelectList(branches, "Id", "Name");
            ViewData["Staff"] = new SelectList(staff, "Id", "Name");
            //ViewData["BankAccounts"] = new SelectList(bankAccounts, "Id", "Name");

        }

        public async Task<IActionResult> OnPostAsync()
        {
            try
            {

                //      var counterParty = await context.Counterparty.FirstOrDefaultAsync(c => c.Code == "vip-customer");
                //      var reason =
                //vm.IsWarrantyCustomer ?
                //    await context.Reason.FirstOrDefaultAsync(x => x.Code == "warranty")
                //: await context.Reason.FirstOrDefaultAsync(x => x.Code == "sale");

                #region Validation
                if (!ModelState.IsValid)
                {
                    await PopulateData(vm.IsCompany); return Page();
                }

                if (vm.HasDelivery && vm.DeliveryStaffId == null)
                {
                    ModelState.AddModelError("vm.DeliveryStaffId", "لطفا پیک را انتخاب کنید");
                    await PopulateData(vm.IsCompany); return Page();
                }

                if (vm.HasOld && vm.OldBatteryCategory == null)
                {
                    ModelState.AddModelError("vm.UsedBatteryCategory", "لطفا نوع باتری داغی را انتخاب کنید");
                    await PopulateData(vm.IsCompany); return Page();
                }
                if (vm.HasOld && vm.OldBatteryAmper == null)
                {
                    ModelState.AddModelError("vm.UsedBatteryAmper", "لطفا آمپر باتری داغی را انتخاب کنید");
                    await PopulateData(vm.IsCompany); return Page();
                }

                if (vm.OrderQuantity <= 0)
                {
                    ModelState.AddModelError("vm.OrderQuantity", "تعداد باتری باید بیشتر از صفر باشد.");
                    await PopulateData(vm.IsCompany); return Page();
                }

                #endregion


                #region Initialization

                var selectedBatteryBrand = await context.Battery.FindAsync(vm.NewBatteryId);
                var selectedVehicle = await context.Vehicle.FindAsync(vm.VehicleId);
                var selectedBranches = await context.Branch.FindAsync(vm.BranchId);
                var selectedStaff = await context.DeliveryStaff.FindAsync(vm.DeliveryStaffId);
                //var selectedBankAccount = await context.BankAccount.FindAsync(vm.BankAccountId);

                var lastOrder = await context.Order.OrderByDescending(x => x.Id).FirstOrDefaultAsync();



                #endregion

                #region NewBatteryQuantityUpdate

                var battery = await context.NewBattery
                    .Include(b => b.Battery)
                    .ThenInclude(b => b.Amper)
                    .FirstOrDefaultAsync(x => x.BatteryId == vm.NewBatteryId && x.BranchId == vm.BranchId);

                if (battery == null)
                {
                    ModelState.AddModelError("vm.NewBatteryId", "این باتری در شعبه انتخاب‌شده موجود نیست.");
                    await PopulateData(vm.IsCompany); return Page();
                }

                if (battery.Quantity < vm.OrderQuantity)
                {
                    ModelState.AddModelError("vm.OrderQuantity", "موجودی باتری در شعبه انتخاب‌شده کافی نیست.");
                    await PopulateData(vm.IsCompany); return Page();
                }

                battery.Quantity -= vm.OrderQuantity;
                #endregion

                #region AddOrder
                var order = new Order
                {
                    BatteryId = battery.Id,
                    VehicleId = vm.VehicleId,
                    PurchaseDate = DateTime.Now,
                    ReplaceDate = DateTime.Today.AddMonths(vm.LifeExpectancy),
                    Comments = vm.Comments,
                    CustomerId = CustomerId ?? 0,
                    DeliveryStaffId = vm.HasDelivery ? vm.DeliveryStaffId : null,
                    BatteryType = vm.IsWarrantyCustomer ? BatteryType.Warranty : BatteryType.New,
                    Quantity = vm.OrderQuantity,
                    Plate = vm.IsCompany ? vm.Plate : null,
                    Department = vm.IsCompany ? vm.Department : null
                };
                context.Order.Add(order);

                #endregion


                var customer = await context.Customer.FindAsync(CustomerId);
                var description = $"{customer?.Name} بابت خرید {vm.OrderQuantity} عدد {selectedBatteryBrand?.Title}";

                #region AddProfitOrDebt
                if (vm.IsDebt)
                {
                    var debt = new Debt
                    {
                        Amount = vm.Amount,
                        Description = description,
                    };
                    context.Debt.Add(debt);
                }
                else
                {
                    var transaction = new Profit
                    {
                        Amount = vm.Amount,
                        Description = description,
                        BranchId = vm.BranchId
                    };
                    context.Profit.Add(transaction);
                }
                #endregion

                var MovementSale = new WarehouseMovement
                {
                    SourceBranchId = vm.BranchId,
                    Quantity = vm.OrderQuantity,
                    MovementType = MovementType.Out,
                    Amperage = battery.Battery.Amper.Amperage,
                    //BatteryCategory = vm.UsedBatteryCategory,
                    Date = DateTime.Now,
                    BatteryType = BatteryType.New,
                    Description = "فروش باتری",
                    MovementReason = MovementReason.Sale,
                    Source = MovementSourceOrDestination.Branch,
                    Destination = MovementSourceOrDestination.Customer,
                    Order = order,
                    Battery = selectedBatteryBrand?.Title
                };

                context.WarehouseMovement.Add(MovementSale);


                if (vm.HasOld)
                {
                    var oldBatteryQuery = context.OldBattery
                        .Where(b => b.BranchId == vm.BranchId && b.BatteryCategory == vm.OldBatteryCategory)
                        .AsSingleQuery();

                    //var oldBattery = await oldBatteryQuery.FirstOrDefaultAsync();

                    //if (oldBattery == null)
                    //{

                    var oldBattery = new OldBattery
                    {
                        Amperage = vm.OldBatteryAmper,
                        BatteryCategory = vm.OldBatteryCategory ?? BatteryCategory.Unknown,
                        BranchId = vm.BranchId,
                        Quantity = vm.OldBatteryQuantity
                    };
                    //    context.OldBattery.Add(oldBattery);
                    //}
                    //else
                    //    oldBattery.Amperage += vm.UsedBatteryAmper;
                    context.OldBattery.Add(oldBattery);

                    var movementIn = new WarehouseMovement
                    {
                        SourceBranchId = vm.BranchId,
                        Quantity = vm.OrderQuantity,
                        MovementType = MovementType.In,
                        BatteryCategory = vm.OldBatteryCategory,
                        Date = DateTime.Now,
                        BatteryType = BatteryType.Old,
                        Description = "باتری داغی",
                        Amperage = vm.OldBatteryAmper,
                        MovementReason = MovementReason.Sale,
                        Source = MovementSourceOrDestination.Customer,
                        Destination = MovementSourceOrDestination.Branch,
                        Order = order,
                        Battery = vm.OldBatteryAmper + " آمپر "

                    };
                    context.WarehouseMovement.Add(movementIn);

                }
                if (vm.IsWarrantyCustomer)
                {
                    var selectedBattery = await context.NewBattery
                        .Include(b => b.Battery)
                        .ThenInclude(b => b.Brand)
                        .FirstAsync(b => b.BatteryId == vm.NewBatteryId);


                    if (selectedBattery.Battery.Brand.WarrantyType == WarrantyType.Credit)
                    {
                        var credit = new Credit
                        {
                            Amount = vm.Amount,
                            Description = " مشتری گارانتی " + selectedBattery.Battery.Title
                        };

                        context.Credit.Add(credit);
                    }

                    var DbWarrantQuery = context.WarrantyBattery
                        .Where(c => c.BatteryId == selectedBattery.BatteryId && c.BranchId == vm.BranchId)
                        .AsQueryable();

                    var existingWarrantyBattery = await DbWarrantQuery.FirstOrDefaultAsync();

                    if (existingWarrantyBattery != null)
                    {
                        existingWarrantyBattery.Quantity += vm.OrderQuantity;
                    }
                    else
                    {
                        var warrantyBattery = new WarrantyBattery
                        {
                            BatteryId = vm.NewBatteryId,
                            BranchId = vm.BranchId,
                            Quantity = vm.OrderQuantity,
                            WarrantyType = selectedBattery.Battery.Brand.WarrantyType
                        };
                        context.WarrantyBattery.Add(warrantyBattery);
                    }

                    var movementIn = new WarehouseMovement
                    {
                        SourceBranchId = vm.BranchId,
                        Quantity = vm.OrderQuantity,
                        MovementType = MovementType.In,
                        BatteryCategory = vm.OldBatteryCategory,
                        Date = DateTime.Now,
                        BatteryType = BatteryType.Warranty,
                        Description = "باتری گارانتی",
                        MovementReason = MovementReason.Sale,
                        Source = MovementSourceOrDestination.Customer,
                        Destination = MovementSourceOrDestination.Branch,
                        Order = order,
                        Battery = selectedBatteryBrand?.Title

                    };

                    context.WarehouseMovement.Add(movementIn);




                }

                if (vm.HasDelivery)
                {
                    var delivery = new Delivery
                    {
                        Order = order,
                        DeliveryStaffId = vm.DeliveryStaffId ?? 0,
                        Date = DateTime.Now,
                        Overtime = vm.Overtime,
                        Quantity = vm.OrderQuantity
                    };
                    context.Delivery.Add(delivery);
                }

                await context.SaveChangesAsync();

                //}

                //var count = context.Customer.Count();
                //if (count % 100 == 0)
                //    TempData["success"] = $" ای ول به ولت وولی به وولت زنبور نزنه یه وری به دولت. سلطان مشتری هات شد " +
                //        $"{count} " +
                //        $"تا.";
                //else



                //SmsHelper smsHelper = new SmsHelper(vm.Name, vm.Phone, configuration);
                //var respone = await smsHelper.SendSms(MessageType.Welcome);
                //if (!respone.IsSuccess)
                //{
                //    TempData["error"] = respone.Message;
                //}

                TempData["success"] = "سفارش با موفقیت ثبت شد.";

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
            var battery = await context.Battery.FirstOrDefaultAsync(c => c.Id == companyId);
            return new JsonResult(battery);
        }
        public async Task<JsonResult> OnGetQuantityAsync(int companyId, int amperId)
        {
            var battery = await context.Battery
                .FirstOrDefaultAsync(c => c.BrandId == companyId && c.AmperId == amperId);
            return new JsonResult(battery);
        }

        public async Task<JsonResult> OnGetPhoneNoAsync(string phoneNo)
        {
            var customer = await context.Customer.FirstOrDefaultAsync(c => c.Phone == phoneNo);
            return new JsonResult(customer);
        }

        // HTMX endpoint: GET /Customers/Orders?handler=BatteryQuantity&BatteryId={batteryId}&BranchId={branchId}
        public async Task<IActionResult> OnGetBatteryQuantityAsync(
            [FromQuery(Name = "vm.NewBatteryId")] int batteryId,
            [FromQuery(Name = "vm.BranchId")] int branchId)
        {
            var quantity = await service.GetQuantityAsync(batteryId, branchId);
            var battery = await context.Battery
                .AsNoTracking()
                .Where(b => b.Id == batteryId)
                .Select(b => new
                {
                    Warranty = b.Brand == null ? 0 : b.Brand.Warranty,
                    LifeExpectancy = b.Brand == null ? 0 : b.Brand.LifeExpectancy,
                    Price = b.Profit

                })
                .FirstOrDefaultAsync();

            var details = new CustomerViewModel
            {
                BatteryQuantity = quantity,
                Warranty = battery?.Warranty ?? 0,
                LifeExpectancy = battery?.LifeExpectancy ?? 0,
                Amount = battery?.Price ?? 0
            };

            return Partial("_BatteryDetails", details);
        }

        public IActionResult OnGetOrderAmount(
            [FromQuery(Name = "unitAmount")] int unitAmount,
            [FromQuery(Name = "vm.OrderQuantity")] int orderQuantity)
        {
            var totalAmount = (long)unitAmount * orderQuantity;
            if (totalAmount < int.MinValue || totalAmount > int.MaxValue)
            {
                return BadRequest("The calculated amount is outside the supported range.");
            }

            return Partial("_OrderAmount", (int)totalAmount);
        }

    }
}
