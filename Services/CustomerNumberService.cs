namespace BatteryPeykCustomers.Services
{
    using BatteryPeykCustomers.Data;
    using BatteryPeykCustomers.Helpers.Enums;
    using Microsoft.EntityFrameworkCore;

    public class CustomerNumberService(ApplicationDbContext db)
    {
        private const int CompanyMax = 99;
        private const int IndividualStart = 100;

        public async Task<int> GetNextAsync(CustomerType type)
        {
            if (type == CustomerType.Company)
            {
                var last = await db.Customer
                    .Where(c => c.CustomerNumber <= CompanyMax)
                    .MaxAsync(c => (int?)c.CustomerNumber) ?? 0;

                if (last >= CompanyMax)
                    throw new InvalidOperationException("Company number range is exhausted.");

                return last + 1;
            }

            var lastIndividual = await db.Customer
                .Where(c => c.CustomerNumber >= IndividualStart)
                .MaxAsync(c => (int?)c.CustomerNumber) ?? (IndividualStart - 1);

            return lastIndividual + 1;
        }
    }
}
