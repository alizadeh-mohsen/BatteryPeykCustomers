using BatteryPeykCustomers.Helpers.Enums;
using System.ComponentModel.DataAnnotations;

namespace BatteryPeykCustomers.Model
{
    public class OldBattery
    {
        [Key]
        public int Id { get; set; }

        public int BatteryId { get; set; }

        public BatteryCategory? BatteryType { get; set; }

        public Battery? Battery { get; set; }

        public required int BranchId { get; set; }

        public Branch? Branch { get; set; }

        [Required(ErrorMessage = "این فیلد اجباری است")]
        public int Quantity { get; set; }

    }
}
