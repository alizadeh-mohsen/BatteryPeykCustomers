using System.ComponentModel.DataAnnotations;

namespace BatteryPeykCustomers.Model
{
    public class Expense
    {
        [Key]
        public int Id { get; set; }

        public DateTime Date { get; set; } = DateTime.Now;

        [Required(ErrorMessage = "این فیلد اجباری است")]
        public required int BranchId { get; set; }

        [Required(ErrorMessage = "این فیلد اجباری است")]
        public required int CounterpartyId { get; set; }

        [Required(ErrorMessage = "این فیلد اجباری است")]
        public required int ReasonId { get; set; }

        public int BankAccountId { get; set; }

        [Required(ErrorMessage = "این فیلد اجباری است")]
        public int Amount { get; set; }

        public Reason Reason { get; set; } = null!;

        public Counterparty Counterparty { get; set; } = null!;

        public Branch Branch { get; set; } = null!;

        public string? Description { get; set; }
    }
}
