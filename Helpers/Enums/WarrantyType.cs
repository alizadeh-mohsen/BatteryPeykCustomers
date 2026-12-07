using System.ComponentModel.DataAnnotations;

namespace BatteryPeykCustomers.Helpers.Enums
{
    public enum WarrantyType
    {
        [Display(Name = "بازگشت وجه")]
        Refund,
        [Display(Name = "اعتبار خرید")]
        Credit,
    }
}
