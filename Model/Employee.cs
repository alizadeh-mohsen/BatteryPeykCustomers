using BatteryPeykCustomers.Helpers.Enums;
using System.ComponentModel.DataAnnotations;

namespace BatteryPeykCustomers.Model
{
    public class Employee
    {
        [Key]
        public int Id { get; set; }

        [Required(ErrorMessage = "این فیلد اجباری است")]

        public required string Name { get; set; }

        [Required(ErrorMessage = "این فیلد اجباری است")]
        public StaffType Stafftype { get; set; }

        public int? FixedSalary { get; set; }

        public int? FeePerdelivery { get; set; }

        public int? OvertimeFeePerDelivery { get; set; }

        public EmployeeType EmployeeType { get; set; }


    }
}
