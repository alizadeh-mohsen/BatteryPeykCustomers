using BatteryPeykCustomers.Helpers.Enums;

namespace BatteryPeykCustomers.Model
{
    public class Battery
    {
        public int Id { get; set; }
        public int AmperId { get; set; }
        public int BrandId { get; set; }

        public Amper? Amper { get; set; }
        public Brand? Brand { get; set; }

        public BatteryCategory BatteryCategory { get; set; }

        public string? Title { get; set; }

        public int? Profit { get; set; }

        //public int Guaranty { get; set; }
        //public int LifeExpectancy { get; set; }

        //[Required(ErrorMessage = "سود را وارد کنید")]
        //public int Profit { get; set; }
    }
}
