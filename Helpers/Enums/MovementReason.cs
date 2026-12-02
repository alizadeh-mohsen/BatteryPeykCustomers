using System.ComponentModel.DataAnnotations;

namespace BatteryPeykCustomers.Helpers.Enums
{
    public enum MovementReason
    {

        [Display(Name = "بار جدید")]
        NewSupply = 1,
        [Display(Name = "فروش")]
        Sale = 2,
        [Display(Name = "ثبت اولیه در سیستم")]
        InitialRegistration = 3,
        [Display(Name = "ویرایش دستی")]
        Edit = 4
    }
}
