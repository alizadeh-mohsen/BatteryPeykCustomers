using BatteryPeykCustomers.Helpers.Enums;
using System.ComponentModel.DataAnnotations;

namespace BatteryPeykCustomers.Model.ViewModel
{
    public class CustomerViewModel
    {
        public string? Phone { get; set; }

        public string? Name { get; set; }

        //public string? Address { get; set; }

        //public string? Vehicle { get; set; }

        //public string? Battery { get; set; }

        //public DateTime? PurchaseDate { get; set; }

        [Required(ErrorMessage = "گارانتی را وارد کنید")]
        public int Warranty { get; set; }

        [Required(ErrorMessage = "عمر مفید را وارد کنید")]
        public int LifeExpectancy { get; set; }

        public string? Comments { get; set; }

        [Required(ErrorMessage = "ماشین را وارد کنید")]
        public int VehicleId { get; set; }
        [Required(ErrorMessage = "باتری را وارد کنید")]
        public int NewBatteryId { get; set; }

        public bool HasUsed { get; set; } = true;
        public bool GuarrantyCustomer { get; set; }
        public int Amount { get; set; }
        public bool IsCompany { get; set; }
        public byte? UsedBatteryAmper { get; set; }
        public int BranchId { get; set; }
        public int CustomerNumber { get; set; }

        public BatteryCategory? UsedBatteryCategory { get; set; }

        public int BankAccountId { get; set; }
        public bool HasDelivery { get; set; }
        public bool IsWarrantyCustomer { get; set; }
        public int? DeliveryStaffId { get; set; }
        public bool Overtime { get; set; } = false;
        public int BatteryQuantity { get; set; }
        public int OrderQuantity { get; set; } = 1;


    }
}
