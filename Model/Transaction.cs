using BatteryPeykCustomers.Helpers.Enums;

namespace BatteryPeykCustomers.Model
{
    public class Transaction
    {
        public int Id { get; set; }

        public int BankAccountId { get; set; }
        public int? OrderId { get; set; }
        public int? ReasonId { get; set; }

        public required DateTime Date { get; set; } = DateTime.Now;
        public long Amount { get; set; }
        public TransactionType TransactionType { get; set; }

        public Reason? Reason { get; set; }
        public BankAccount? BankAccount { get; set; }

    }
}
