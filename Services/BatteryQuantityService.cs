namespace BatteryPeykCustomers.Services
{
    using BatteryPeykCustomers.Data;
    using Microsoft.EntityFrameworkCore;

    public class BatteryQuantityService(ApplicationDbContext db)
    {
        public async Task<int> GetQuantityAsync(int BatteryId, int branchId)
        {
            var query = db.NewBattery.AsNoTracking()
                .Where(c => c.BatteryId == BatteryId && c.BranchId == branchId)
                .AsQueryable();

            var quantity = await query
                .Select(c => c.Quantity).FirstOrDefaultAsync();

            return quantity;
        }
    }
}
