using System.ComponentModel.DataAnnotations;

namespace BatteryPeykCustomers.Model
{
    public class Warranty
    {
        [Key]
        public int Id { get; set; }

        public int AmperId { get; set; }

        public int BrandId { get; set; }

        public Amper Amper { get; set; } 

        public Brand? Brand { get; set; } 

        public long Amount { get; set; }

        public DateTime Date { get; set; } = DateTime.Now;



    }


}
