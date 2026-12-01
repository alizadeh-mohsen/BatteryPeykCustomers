using BatteryPeykCustomers.Helpers.Enums;

namespace BatteryPeykCustomers.Model
{
    public class Transaction
    {
        public int Id { get; set; }
        public required DateTime Date { get; set; } = DateTime.Now;
        public TransactionType TransactionType { get; set; }
        public long Amount { get; set; }

        public required int BranchId { get; set; }
        public int? CounterpartyId { get; set; }
        public int? BankAccountId { get; set; }
        public int? OrderId { get; set; }
        public int? ReasonId { get; set; }


        public Branch Branch { get; set; } = null!;
        public Counterparty Counterparty { get; set; } = null!;
        public BankAccount BankAccount { get; set; } = null!;
        public Reason Reason { get; set; } = null!;
        public Order Order { get; set; } = null!;
        public string? Description { get; set; }
    }
}
