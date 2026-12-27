namespace BatteryPeykCustomers.Model
{
    public class Delivery
    {
        public int Id { get; set; }

        public int? OrderId { get; set; }
        public Order? Order { get; set; }
        public int DeliveryStaffId { get; set; }
        public DeliveryStaff? DeliveryStaff { get; set; }
        public bool Overtime { get; set; }
        public DateTime Date { get; set; } = DateTime.Now;

        public int Quantity { get; set; }

        public int? WarehouseMovementId { get; set; }
        public WarehouseMovement? WarehouseMovement { get; set; }

    }
}
