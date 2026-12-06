using System.ComponentModel.DataAnnotations;

namespace BatteryPeykCustomers.Helpers.Enums
{
    public enum MovementType
    {

        [Display(Name = "ورود")]
        In = 1,
        [Display(Name = "خروج")]
        Out = 2,
        [Display(Name = "انتقال")]
        Transfer = 3,
        [Display(Name = "تصحیح")]
        Correction = 4,



    }
}
