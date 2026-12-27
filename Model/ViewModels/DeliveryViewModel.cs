using BatteryPeykCustomers.Helpers.Enums;

namespace BatteryPeykCustomers.Model.ViewModels
{
    public class DeliveryViewModel
    {
        public int Id { get; set; }

        public int? OrderId { get; set; }
        public Order? Order { get; set; }
        public int DeliveryStaffId { get; set; }
        public DeliveryStaff? DeliveryStaff { get; set; }
        public bool Overtime { get; set; }
        public DateTime Date { get; set; } = DateTime.Now;

        public int Quantity { get; set; }
        public int? DeliveryId { get; set; }
        public Delivery? Delivery { get; set; }
        public int? SourceBranchId { get; set; }
        public Branch? SourceBranch { get; set; }
        public int? DestinationBranchId { get; set; }
        public Branch? DestinationBranch { get; set; }
        public BatteryCategory? BatteryCategory { get; set; }
        public int? Amperage { get; set; }
        public MovementType MovementType { get; set; }
        public MovementSourceOrDestination Source { get; set; }
        public MovementSourceOrDestination Destination { get; set; }
        public MovementReason MovementReason { get; set; }
        public BatteryType? BatteryType { get; set; }
        public string? Battery { get; set; }
        public string? Description { get; set; }
    }
}
