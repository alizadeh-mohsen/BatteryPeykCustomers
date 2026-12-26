using System.ComponentModel.DataAnnotations;

namespace BatteryPeykCustomers.Model
{
    public class Profit
    {
        public int Id { get; set; }

        public DateTime Date { get; set; } = DateTime.Now;

        [Required(ErrorMessage = "این فیلد اجباری است")]
        public long Amount { get; set; }

        //[Required(ErrorMessage = "این فیلد اجباری است")]
        //public int CounterpartyId { get; set; }

        [Required(ErrorMessage = "این فیلد اجباری است")]
        public int BranchId { get; set; }

        public Branch? Branch { get; set; }

        //public Counterparty Counterparty { get; set; }

        public string? Description { get; set; }

    }
}
