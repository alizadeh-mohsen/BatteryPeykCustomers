using System.ComponentModel.DataAnnotations;

namespace BatteryPeykCustomers.Helpers.Enums
{
    public enum MovementReason
    {

        [Display(Name = "بار جدید")]
        NewSupply = 1,
        [Display(Name = "فروش")]
        Sale = 2,
        [Display(Name = "انتقال بین شعب")]
        Relocation = 3,
        //[Display(Name = "ویرایش دستی")]
        //Edit = 4
    }
}
