using BatteryPeykCustomers.Helpers.Enums;
using System.ComponentModel.DataAnnotations;

namespace BatteryPeykCustomers.Model
{
    public class Brand
    {
        [Key]
        public int Id { get; set; }

        [Required(ErrorMessage = "این فیلد اجباری است")]
        public required string Title { get; set; }

        public int Warranty { get; set; }

        public int LifeExpectancy { get; set; }
        public WarrantyType WarrantyType { get; set; }
    }
}
