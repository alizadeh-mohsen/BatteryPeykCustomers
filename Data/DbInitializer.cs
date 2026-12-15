using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace BatteryPeykCustomers.Data
{
    public class DbInitializer : IDbInitializer
    {
        private readonly ApplicationDbContext _db;
        private readonly UserManager<IdentityUser> _userManager;

        public DbInitializer(ApplicationDbContext applicationDbContext, UserManager<IdentityUser> userManager)
        {
            this._db = applicationDbContext;
            this._userManager = userManager;
        }
        public void Initialize()
        {
            try
            {
                if (_db.Database.GetPendingMigrations().Count() > 0)
                {
                    _db.Database.Migrate();
                }

                SeedReasons();

                var user = _userManager.FindByNameAsync("Qwerty").GetAwaiter().GetResult();
                if (user == null)
                {
                    var result = _userManager.CreateAsync(new IdentityUser
                    {
                        UserName = "Qwerty",
                        Email = "Soltan@batterypeyk.com",
                        EmailConfirmed = true,
                    }, "Qwerty@1").GetAwaiter().GetResult();
                    if (result != null)
                    {
                        _db.Database.Migrate();
                    }
                }
            }
            catch (Exception)
            {

                throw;
            }
        }

        private void SeedReasons()
        {

            if (!_db.Reason.Any())
            {
                var reasons = new List<Model.Reason> {
            new() { Title="فروش باتری" ,Code="Battery_Sale"},
            new Model.Reason{ Title="گارانتی باتری" ,Code="Battery_Warranty"}
                };


                _db.Reason.AddRange(reasons);
            }

            //if (!_db.Branch.Any())
            //{
            //    var branches = new List<Branch> {
            //new() { Name="مرکز" },
            //new() { Name="کاشانی" }
            //};

            //    _db.Branch.AddRange(branches);
            //}


            //if (!_db.Amper.Any() || !_db.Brand.Any() || !_db.Battery.Any())
            //{


            //    var ampers = new List<Amper> {
            //new Amper{Amperage=35, Title="35 آمپر"},
            //new Amper{Amperage=45, Title="45 آمپر"},
            //new Amper{Amperage=55, Title="55 آمپر"},
            //};

            //    _db.Amper.AddRange(ampers);
            //}


            //if (!_db.Brand.Any())
            //{

            //    var brand = new List<Brand> {
            //new Brand{ Title="اوربیتال", Warranty=12,WarrantyType=WarrantyType.Credit},
            //new Brand{ Title="صبا", Warranty=24,WarrantyType=WarrantyType.Refund},
            //new Brand{ Title="آکو", Warranty=36,WarrantyType=WarrantyType.Refund},
            //};

            //    _db.Brand.AddRange(brand);
            //}


            //if (!_db.Battery.Any())
            //{
            //    var batteries = new List<Battery> {
            //    new Battery{ AmperId=1, BrandId=1, Title="اوربیتال 35 آمپر" ,Price=100000,BatteryCategory=BatteryCategory.Motorcycle},
            //    new Battery{ AmperId=2, BrandId=1, Title="اوربیتال 45 آمپر", Price=120000,BatteryCategory=BatteryCategory.Light},
            //    new Battery{ AmperId=3, BrandId=1, Title="اوربیتال 55 آمپر", Price=140000,BatteryCategory=BatteryCategory.Heavy},
            //    new Battery{ AmperId=1, BrandId=2, Title="صبا 35 آمپر", Price=110000,BatteryCategory=BatteryCategory.Motorcycle},
            //    new Battery{ AmperId=2, BrandId=2, Title="صبا 45 آمپر", Price=130000,BatteryCategory=BatteryCategory.Light},
            //    new Battery{ AmperId=3, BrandId=2, Title="صبا 55 آمپر", Price=150000,BatteryCategory=BatteryCategory.Motorcycle},
            //    new Battery{ AmperId=1, BrandId=3, Title="آکو 35 آمپر", Price=120000,BatteryCategory=BatteryCategory.Heavy},
            //    new Battery{ AmperId=2, BrandId=3, Title="آکو 45 آمپر", Price=140000,BatteryCategory=BatteryCategory.Light},
            //    new Battery{ AmperId=3, BrandId=3, Title="آکو 55 آمپر", Price=160000,BatteryCategory=BatteryCategory.Heavy},
            //    };

            //    _db.Battery.AddRange(batteries);
            //}
            //if (!_db.Branch.Any())
            //{
            //    var branches = new List<Branch> {
            //new() { Name="مرکز" },
            //new() { Name="کاشانی" }
            //};

            //    _db.Branch.AddRange(branches);
            //}


            //if (!_db.Amper.Any() || !_db.Brand.Any() || !_db.Battery.Any())
            //{


            //    var ampers = new List<Amper> {
            //new Amper{Amperage=35, Title="35 آمپر"},
            //new Amper{Amperage=45, Title="45 آمپر"},
            //new Amper{Amperage=55, Title="55 آمپر"},
            //};

            //    _db.Amper.AddRange(ampers);
            //}


            //if (!_db.Brand.Any())
            //{

            //    var brand = new List<Brand> {
            //new Brand{ Title="اوربیتال", Warranty=12,WarrantyType=WarrantyType.Credit},
            //new Brand{ Title="صبا", Warranty=24,WarrantyType=WarrantyType.Refund},
            //new Brand{ Title="آکو", Warranty=36,WarrantyType=WarrantyType.Refund},
            //};

            //    _db.Brand.AddRange(brand);
            //}


            //if (!_db.Battery.Any())
            //{
            //    var batteries = new List<Battery> {
            //    new Battery{ AmperId=1, BrandId=1, Title="اوربیتال 35 آمپر" ,Price=100000,BatteryCategory=BatteryCategory.Motorcycle},
            //    new Battery{ AmperId=2, BrandId=1, Title="اوربیتال 45 آمپر", Price=120000,BatteryCategory=BatteryCategory.Light},
            //    new Battery{ AmperId=3, BrandId=1, Title="اوربیتال 55 آمپر", Price=140000,BatteryCategory=BatteryCategory.Heavy},
            //    new Battery{ AmperId=1, BrandId=2, Title="صبا 35 آمپر", Price=110000,BatteryCategory=BatteryCategory.Motorcycle},
            //    new Battery{ AmperId=2, BrandId=2, Title="صبا 45 آمپر", Price=130000,BatteryCategory=BatteryCategory.Light},
            //    new Battery{ AmperId=3, BrandId=2, Title="صبا 55 آمپر", Price=150000,BatteryCategory=BatteryCategory.Motorcycle},
            //    new Battery{ AmperId=1, BrandId=3, Title="آکو 35 آمپر", Price=120000,BatteryCategory=BatteryCategory.Heavy},
            //    new Battery{ AmperId=2, BrandId=3, Title="آکو 45 آمپر", Price=140000,BatteryCategory=BatteryCategory.Light},
            //    new Battery{ AmperId=3, BrandId=3, Title="آکو 55 آمپر", Price=160000,BatteryCategory=BatteryCategory.Heavy},
            //    };

            //    _db.Battery.AddRange(batteries);
            //}
            _db.SaveChanges();
        }
    }
}
