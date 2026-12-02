using BatteryPeykCustomers.Helpers.Enums;
using System.ComponentModel.DataAnnotations;

namespace BatteryPeykCustomers.Model.ViewModels
{
    public class NewBatteryEditVm
    {
        public int Id { get; set; }
        [Required(ErrorMessage = "این آیتم اجباری است")]
        public int BranchId { get; set; }

        [Required(ErrorMessage = "این آیتم اجباری است")]
        public int AmperId { get; set; }

        [Required(ErrorMessage = "این آیتم اجباری است")]
        public int BrandId { get; set; }
        public BatteryType BatteryType { get; set; }
        [Required(ErrorMessage = "سود را وارد کنید")]
        public int Profit { get; set; }

        [Required(ErrorMessage = "این فیلد اجباری است")]
        public int Quantity { get; set; }

        [Required(ErrorMessage = "این آیتم اجباری است")]
        public int AlertQuantity { get; set; }
    }
}
