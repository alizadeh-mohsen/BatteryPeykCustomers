using BatteryPeykCustomers.Helpers.Enums;
using System.ComponentModel.DataAnnotations;

namespace BatteryPeykCustomers.Model
{
    public class NewBattery
    {
        [Key]
        public int Id { get; set; }
        public int BatteryId { get; set; }
        public int BranchId { get; set; }

        public BatteryCategory BatteryType { get; set; }
        public Battery? Battery { get; set; }
        public Branch? Branch { get; set; }

        [Required(ErrorMessage = "این فیلد اجباری است")]
        public int Quantity { get; set; }

        [Required(ErrorMessage = "این فیلد اجباری است")]
        public int AlertQuantity { get; set; }

    }
}
