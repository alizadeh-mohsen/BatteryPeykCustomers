using System.ComponentModel.DataAnnotations;

namespace BatteryPeykCustomers.Helpers.Enums
{
    public enum MovementSourceOrDestination
    {

        [Display(Name = "تامین کننده")]
        Supplier = 1,
        [Display(Name = "مشتری")]
        Customer = 2,
        [Display(Name = "انبار")]
        Branch = 3,
    }
}
