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


        public Branch Branch { get; set; } 
        public Counterparty Counterparty { get; set; } 
        public BankAccount BankAccount { get; set; } 
        public Reason Reason { get; set; } 
        public Order Order { get; set; } 
        public string? Description { get; set; }
    }
}
