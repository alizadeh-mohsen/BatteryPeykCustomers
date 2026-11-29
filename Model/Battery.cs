using BatteryPeykCustomers.Helpers.Enums;
using System.ComponentModel.DataAnnotations;

namespace BatteryPeykCustomers.Model
{
    public class Battery
    {
        [Key]
        public int Id { get; set; }

        public int AmperId { get; set; }

        public int BatteryBrandId { get; set; }

        public BatteryType BatteryType { get; set; }

        public string Title => $"{BatteryType} {Amper?.Title}";

        public Amper? Amper { get; set; }

        public Brand? Brand { get; set; }
    }
}
