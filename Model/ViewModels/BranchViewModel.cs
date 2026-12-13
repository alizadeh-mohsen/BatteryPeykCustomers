namespace BatteryPeykCustomers.Model.ViewModels
{
    public class BranchViewModel
    {
        public int Id { get; set; }
        public string? Name { get; set; }
        public int NewBatteriesCount { get; set; }
        public int OldBatteriesCount { get; set; }
        public int UsedBatteriesCount { get; set; }
        public int WarrantyBatteriesCount { get; set; }

    }
}
