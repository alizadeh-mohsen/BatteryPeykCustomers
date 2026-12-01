using System.ComponentModel.DataAnnotations;

namespace BatteryPeykCustomers.Model
{
    public class Profit
    {
        [Key]
        public int Id { get; set; }

        public DateTime Date { get; set; } = DateTime.Now;

        [Required(ErrorMessage = "این فیلد اجباری است")]
        public long Amount { get; set; }

        [Required(ErrorMessage = "این فیلد اجباری است")]
        public int CounterpartyId { get; set; }

        [Required(ErrorMessage = "این فیلد اجباری است")]
        public int ReasonId { get; set; }

        public Reason Reason { get; set; } = null!;

        public Counterparty Counterparty { get; set; } = null!;

        public string? Description { get; set; }

    }
}
