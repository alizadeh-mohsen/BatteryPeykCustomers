using System.ComponentModel.DataAnnotations;

namespace BatteryPeykCustomers.Helpers.Enums
{
    public enum WarrantyType
    {
        [Display(Name = "باتری معادل")]
        Refund,
        [Display(Name = "اعتبار خرید")]
        Credit,
    }
}
