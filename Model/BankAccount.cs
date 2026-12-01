using System.ComponentModel.DataAnnotations;

namespace BatteryPeykCustomers.Model
{
    public class BankAccount
    {
        [Key]
        public int Id { get; set; }

        [Required(ErrorMessage = "این فیلد اجباری است")]

        public required string Name { get; set; }

        [Required(ErrorMessage = "این فیلد اجباری است")]

        public required string AccountNumber { get; set; }
        public bool IsDefault { get; set; } = false;

    }
}
