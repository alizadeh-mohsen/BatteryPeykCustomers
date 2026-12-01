using System.ComponentModel.DataAnnotations;

namespace BatteryPeykCustomers.Model
{
    public class Order
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public int CustomerId { get; set; }
        public Customer Customer { get; set; } = null!;

        [Required]
        public int VehicleId { get; set; }
        public Vehicle? Vehicle { get; set; } = null!;

        [Required]
        public int BatteryId { get; set; }
        public NewBattery? Battery { get; set; } = null!;

        public ICollection<Transaction>? Transactions { get; set; } = new List<Transaction>();

        public DateTime PurchaseDate { get; set; }

        public DateTime ReplaceDate { get; set; }

        public string? Comments { get; set; }

        public int Sms { get; set; }

        public required string InvoiceNumber { get; set; }

    }
}
