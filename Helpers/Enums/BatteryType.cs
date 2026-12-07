using System.ComponentModel.DataAnnotations;

namespace BatteryPeykCustomers.Helpers.Enums
{
    public enum BatteryType
    {
        [Display(Name = "باتری نو")]
        New,
        [Display(Name = "داغی")]
        Old,
        [Display(Name = "باتری معیوب ")]
        Warranty,
        [Display(Name = "برق دار")]
        Refurbished,
        [Display(Name = "موتورسیکلت")]
        Motorcycle,
        [Display(Name = "یو پی اس")]
        UPS
    }
}
