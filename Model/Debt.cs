using System.ComponentModel.DataAnnotations;

namespace BatteryPeykCustomers.Model
{
    public class Debt
    {
        [Key]
        public int Id { get; set; }

        public DateTime Date { get; set; } = DateTime.Now;

        public long? Amount { get; set; }

        public int CounterpartyId { get; set; }

        public int CustomerId { get; set; }

        public int ReasonId { get; set; }

        //public DateTime? DueDate { get; set; }

        public bool Settled { get; set; } = false;

        public Reason? Reason { get; set; }

        public Counterparty? Counterparty { get; set; }
        public Customer? Customer { get; set; }

        public string? Battery { get; set; }
        public string? Description { get; set; }
    }
}
