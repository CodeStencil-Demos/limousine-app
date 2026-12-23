namespace Infrastructure.Repositories
{
    public class ServiceRateRepository(LimousineAppContext context) : IServiceRateRepository
    {

        //GetAll
        public async Task<IEnumerable<ServiceRate>> GetAllAsync()
        {
            return await context.ServiceRates
                .ToListAsync();
        }

        //GetById
        public async Task<ServiceRate?> GetByIdAsync(int id)
        {
            return await context.ServiceRates
                .FirstOrDefaultAsync(a => a.ServiceRateId == id);
        }

        //GetPaged
        public async Task<(IEnumerable<ServiceRate> Items, int TotalCount)> GetPagedAsync(
            int pageNumber,
            int pageSize,
            string? searchTerm,
            string? sortColumn,
            bool isDescending)
        {
            var query = context.ServiceRates
                .AsQueryable();

            // Apply Search Filtering
            if (!string.IsNullOrWhiteSpace(searchTerm))
            {
                var term = searchTerm.Trim();
                query = query.Where(a =>
                    a.ServiceType.Contains(term));
            }

            // Get total count before pagination
            var totalCount = await query.CountAsync();

            // Apply sorting
            query = sortColumn?.ToLowerInvariant() switch
            {
                "servicetype" => isDescending
                    ? query.OrderByDescending(a => a.ServiceType).ThenBy(a => a.ServiceRateId)
                    : query.OrderBy(a => a.ServiceType).ThenBy(a => a.ServiceRateId),
                "hourlyrate" => isDescending
                    ? query.OrderByDescending(a => a.HourlyRate).ThenBy(a => a.ServiceRateId)
                    : query.OrderBy(a => a.HourlyRate).ThenBy(a => a.ServiceRateId),
                _ => query.OrderBy(a => a.ServiceRateId)  // Default sorting
            };

            // Apply pagination
            var items = await query
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            return (items, totalCount);
        }

        //Create
        public async Task<ServiceRate> AddAsync(ServiceRate servicerate)
        {
            context.ServiceRates.Add(servicerate);
            await context.SaveChangesAsync();
            return servicerate;
        }

        //Update
        public async Task<ServiceRate> UpdateAsync(ServiceRate servicerate)
        {
            var existingServiceRate = await context.ServiceRates
                .FirstOrDefaultAsync(a => a.ServiceRateId == servicerate.ServiceRateId)
                ?? throw new KeyNotFoundException($"ServiceRate with ID {servicerate.ServiceRateId} not found");

            // Update the existing entity's properties
            context.Entry(existingServiceRate).CurrentValues.SetValues(servicerate);
            await context.SaveChangesAsync();

            return existingServiceRate;
        }

        //Delete
        public async Task DeleteAsync(int id)
        {
            var servicerate = await context.ServiceRates.FindAsync(id);
            if (servicerate != null)
            {
                context.ServiceRates.Remove(servicerate);
                await context.SaveChangesAsync();
            }
        }

    }
}
