using BatteryPeykCustomers.Helpers.Enums;

namespace BatteryPeykCustomers.Model
{
    public class Movement
    {
        public int Id { get; set; }
        public required DateTime Date { get; set; } = DateTime.Now;
        public required int BranchId { get; set; }
        public int? BrandId { get; set; }
        public int? Quantity { get; set; }
        public MovementType MovementType { get; set; }
        public MovementSourceOrDestination Source { get; set; }
        public MovementSourceOrDestination Destination { get; set; }
        public MovementReason MovementReason { get; set; }
        public Branch? Branch { get; set; }
        public string? Description { get; set; }
    }
}
