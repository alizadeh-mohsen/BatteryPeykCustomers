using BatteryPeykCustomers.Helpers.Enums;
using System.ComponentModel.DataAnnotations;

namespace BatteryPeykCustomers.Model
{
    public class Customer
    {
        public int Id { get; set; }

        public required int CustomerNumber { get; set; }

        [MaxLength(20)]
        [Required(ErrorMessage = "این فیلد اجباری است")]
        public required string Phone { get; set; }

        [Required(ErrorMessage = "این فیلد اجباری است")]
        public required string Name { get; set; }

        public string? Address { get; set; }

        public ICollection<Order> Orders { get; set; } = new List<Order>();

        public CustomerType CustomerType { get; set; }


    }
}
