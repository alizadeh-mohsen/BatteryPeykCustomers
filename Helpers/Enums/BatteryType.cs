using System.ComponentModel.DataAnnotations;

namespace BatteryPeykCustomers.Helpers.Enums
{
    public enum BatteryType
    {
        [Display(Name = "نو")]
        New,
        [Display(Name = "داغی")]
        Old,
        [Display(Name = "گارانتی")]
        Warranty,
        [Display(Name = "برق دار")]
        Refurbished,
        [Display(Name = "موتورسیکلت")]
        Motorcycle,
        [Display(Name = "UPS")]
        UPS
    }
}
