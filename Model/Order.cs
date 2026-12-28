using BatteryPeykCustomers.Helpers.Enums;
using System.ComponentModel.DataAnnotations;

namespace BatteryPeykCustomers.Model
{
    public class Order
    {
        [Key]
        public int Id { get; set; }
        public int CustomerId { get; set; }
        public Customer? Customer { get; set; }

        public int? DeliveryStaffId { get; set; }
        public DeliveryStaff? DeliveryStaff { get; set; }

        public int VehicleId { get; set; }
        public Vehicle? Vehicle { get; set; }

        public int BatteryId { get; set; }
        public NewBattery? NewBattery { get; set; }
        public BatteryType BatteryType { get; set; }

        public DateTime PurchaseDate { get; set; }

        public DateTime ReplaceDate { get; set; }

        public string? Comments { get; set; }

        public bool SmsSent { get; set; }

        public int Quantity { get; set; } = 1;
        public string? Plate { get; set; }
        public string? Department { get; set; }

    }
}
