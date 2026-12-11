using System.ComponentModel.DataAnnotations;

namespace BatteryPeykCustomers.Helpers.Enums
{
    public enum BatteryCategory
    {
        [Display(Name = "سبک")]
        Light,
        [Display(Name = "سنگین")]
        Heavy,
        [Display(Name = "خارجی")]
        International,
        [Display(Name = "موتورسیکلت")]
        Motorcycle,
        [Display(Name = "UPS")]
        UPS,
        [Display(Name = "Unknown")]
        Unknown
    }
}
