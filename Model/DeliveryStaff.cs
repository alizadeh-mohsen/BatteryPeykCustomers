using System.ComponentModel.DataAnnotations;

namespace BatteryPeykCustomers.Model
{
    public class DeliveryStaff
    {
        [Key]
        public int Id { get; set; }

        [Required(ErrorMessage = "این فیلد اجباری است")]

        public required string Name { get; set; }

        //[Required(ErrorMessage = "این فیلد اجباری است")]
        //public StaffType Stafftype { get; set; }

        //public int? FixedSalary { get; set; }

        [Required(ErrorMessage = "این فیلد اجباری است")]
        public int FeePerDelivery { get; set; }

        [Required(ErrorMessage = "این فیلد اجباری است")]
        public int OvertimeFeePerDelivery { get; set; }

        //public EmployeeType EmployeeType { get; set; }


    }
}
