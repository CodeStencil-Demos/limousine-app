namespace Infrastructure.Repositories
{
    public class DriverRepository(LimousineAppContext context) : IDriverRepository
    {

        //GetAll
        public async Task<IEnumerable<Driver>> GetAllAsync()
        {
            return await context.Drivers
                .Include(a => a.State)
                .ToListAsync();
        }

        //GetById
        public async Task<Driver?> GetByIdAsync(int id)
        {
            return await context.Drivers
                .Include(a => a.State)
                .FirstOrDefaultAsync(a => a.DriverId == id);
        }

        //GetPaged
        public async Task<(IEnumerable<Driver> Items, int TotalCount)> GetPagedAsync(
            int pageNumber,
            int pageSize,
            string? searchTerm,
            string? sortColumn,
            bool isDescending)
        {
            var query = context.Drivers
                .Include(a => a.State)
                .AsQueryable();

            // Apply Search Filtering
            if (!string.IsNullOrWhiteSpace(searchTerm))
            {
                var term = searchTerm.Trim();
                query = query.Where(a =>
                    a.Name.Contains(term)
                    || (a.AddressLine1 != null && a.AddressLine1.Contains(term))
                    || (a.AddressLine2 != null && a.AddressLine2.Contains(term))
                    || (a.City != null && a.City.Contains(term))
                    || (a.ZipCode != null && a.ZipCode.Contains(term))
                    || (a.Phone != null && a.Phone.Contains(term))
                    || (a.OtherDetails != null && a.OtherDetails.Contains(term))
                    || a.State!.StateName.Contains(term));
            }

            // Get total count before pagination
            var totalCount = await query.CountAsync();

            // Apply sorting
            query = sortColumn?.ToLowerInvariant() switch
            {
                "name" => isDescending
                    ? query.OrderByDescending(a => a.Name).ThenBy(a => a.DriverId)
                    : query.OrderBy(a => a.Name).ThenBy(a => a.DriverId),
                "addressline1" => isDescending
                    ? query.OrderByDescending(a => a.AddressLine1).ThenBy(a => a.DriverId)
                    : query.OrderBy(a => a.AddressLine1).ThenBy(a => a.DriverId),
                "addressline2" => isDescending
                    ? query.OrderByDescending(a => a.AddressLine2).ThenBy(a => a.DriverId)
                    : query.OrderBy(a => a.AddressLine2).ThenBy(a => a.DriverId),
                "city" => isDescending
                    ? query.OrderByDescending(a => a.City).ThenBy(a => a.DriverId)
                    : query.OrderBy(a => a.City).ThenBy(a => a.DriverId),
                "stateid" => isDescending
                    ? query.OrderByDescending(a => a.State!.StateName).ThenBy(a => a.DriverId)
                    : query.OrderBy(a => a.State!.StateName).ThenBy(a => a.DriverId),
                "zipcode" => isDescending
                    ? query.OrderByDescending(a => a.ZipCode).ThenBy(a => a.DriverId)
                    : query.OrderBy(a => a.ZipCode).ThenBy(a => a.DriverId),
                "phone" => isDescending
                    ? query.OrderByDescending(a => a.Phone).ThenBy(a => a.DriverId)
                    : query.OrderBy(a => a.Phone).ThenBy(a => a.DriverId),
                "otherdetails" => isDescending
                    ? query.OrderByDescending(a => a.OtherDetails).ThenBy(a => a.DriverId)
                    : query.OrderBy(a => a.OtherDetails).ThenBy(a => a.DriverId),
                _ => query.OrderBy(a => a.DriverId)  // Default sorting
            };

            // Apply pagination
            var items = await query
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            return (items, totalCount);
        }

        //Create
        public async Task<Driver> AddAsync(Driver driver)
        {
            context.Drivers.Add(driver);
            await context.SaveChangesAsync();
            return driver;
        }

        //Update
        public async Task<Driver> UpdateAsync(Driver driver)
        {
            var existingDriver = await context.Drivers
                .FirstOrDefaultAsync(a => a.DriverId == driver.DriverId)
                ?? throw new KeyNotFoundException($"Driver with ID {driver.DriverId} not found");

            // Update the existing entity's properties
            context.Entry(existingDriver).CurrentValues.SetValues(driver);
            await context.SaveChangesAsync();

            return existingDriver;
        }

        //Delete
        public async Task DeleteAsync(int id)
        {
            var driver = await context.Drivers.FindAsync(id);
            if (driver != null)
            {
                context.Drivers.Remove(driver);
                await context.SaveChangesAsync();
            }
        }

    }
}
