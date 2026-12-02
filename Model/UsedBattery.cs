using BatteryPeykCustomers.Helpers.Enums;
using System.ComponentModel.DataAnnotations;

namespace BatteryPeykCustomers.Model
{
    public class UsedBattery
    {
        [Key]
        public int Id { get; set; }
        public int BatteryId { get; set; }

        public BatteryType BatteryType { get; set; }

        public Battery? Battery { get; set; }

        public required int BranchId { get; set; }
        public Branch? Branch { get; set; }

        [Required(ErrorMessage = "این فیلد اجباری است")]
        public required int Quantity { get; set; }

    }
}
