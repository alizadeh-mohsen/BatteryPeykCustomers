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

        //[Required(ErrorMessage = "این فیلد اجباری است")]
        //public int Quantity { get; set; }

    }
}
