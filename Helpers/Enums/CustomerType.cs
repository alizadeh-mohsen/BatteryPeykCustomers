using System.ComponentModel.DataAnnotations;

namespace BatteryPeykCustomers.Helpers.Enums
{
    public enum CustomerType
    {
        [Display(Name = "شخص")]
        Individual,
        [Display(Name = "شرکت")]
        Company
    }
}
