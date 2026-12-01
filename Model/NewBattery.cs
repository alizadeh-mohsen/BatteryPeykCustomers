using BatteryPeykCustomers.Helpers.Enums;
using System.ComponentModel.DataAnnotations;

namespace BatteryPeykCustomers.Model
{
    public class NewBattery
    {
        [Key]
        public int Id { get; set; }

        public int AmperId { get; set; }

        public int BrandId { get; set; }

        public BatteryType BatteryType { get; set; }

        public string Title => $"{Brand?.Title} {Amper?.Title}";

        public Amper Amper { get; set; } = null!;

        public Brand? Brand { get; set; } = null!;

        public int BranchId { get; set; }
        public Branch Branch { get; set; } = null!;

        [Required(ErrorMessage = "سود را وارد کنید")]
        public int Profit { get; set; }

        [Required(ErrorMessage = "این فیلد اجباری است")]
        public int Quantity { get; set; }

        public int AlertQuantity { get; set; }

    }
}
