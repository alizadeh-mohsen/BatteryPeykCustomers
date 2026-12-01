using BatteryPeykCustomers.Helpers.Enums;
using System.ComponentModel.DataAnnotations;

namespace BatteryPeykCustomers.Model
{
    public class UsedBattery
    {
        [Key]
        public int Id { get; set; }
        public int AmperId { get; set; }

        public int BrandId { get; set; }

        public BatteryType BatteryType { get; set; }

        public string Title => $"{Brand?.Title} {Amper?.Title}";

        public Amper Amper { get; set; } = null!;

        public Brand? Brand { get; set; } = null!;

        public required int BranchId { get; set; }
        public Branch Branch { get; set; } = null!;

        [Required(ErrorMessage = "این فیلد اجباری است")]
        public required int Quantity { get; set; }

    }
}
