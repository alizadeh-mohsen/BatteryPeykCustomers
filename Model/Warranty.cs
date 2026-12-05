using System.ComponentModel.DataAnnotations;

namespace BatteryPeykCustomers.Model
{
    public class Warranty
    {
        [Key]
        public int Id { get; set; }

        //public int AmperId { get; set; }

        public int BatteryId { get; set; }

        //public Amper? Amper { get; set; }

        public Battery? Battery { get; set; }

        public long Amount { get; set; }

        public DateTime Date { get; set; } = DateTime.Now;



    }


}
