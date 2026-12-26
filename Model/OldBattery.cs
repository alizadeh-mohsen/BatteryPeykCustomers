using BatteryPeykCustomers.Helpers.Enums;
using System.ComponentModel.DataAnnotations;

namespace BatteryPeykCustomers.Model
{
    public class OldBattery
    {
        [Key]
        public int Id { get; set; }

        public BatteryCategory BatteryCategory { get; set; }
        public int Amperage { get; set; }
        public int BranchId { get; set; }
        public Branch? Branch { get; set; }
        public DateTime? SellDate { get; set; }

        [Range(1, int.MaxValue, ErrorMessage = "تعداد باید حداقل 1 باشد.")]
        public int Quantity { get; set; }
    }
}
