namespace Infrastructure.Repositories
{
    public class LimousineRepository(LimousineAppContext context) : ILimousineRepository
    {

        //GetAll
        public async Task<IEnumerable<Limousine>> GetAllAsync()
        {
            return await context.Limousines
                .ToListAsync();
        }

        //GetById
        public async Task<Limousine?> GetByIdAsync(int id)
        {
            return await context.Limousines
                .FirstOrDefaultAsync(a => a.LimousineId == id);
        }

        //GetPaged
        public async Task<(IEnumerable<Limousine> Items, int TotalCount)> GetPagedAsync(
            int pageNumber,
            int pageSize,
            string? searchTerm,
            string? sortColumn,
            bool isDescending)
        {
            var query = context.Limousines
                .AsQueryable();

            // Apply Search Filtering
            if (!string.IsNullOrWhiteSpace(searchTerm))
            {
                var term = searchTerm.Trim();
                query = query.Where(a =>
                    a.LicensePlate.Contains(term)
                    || a.Make.Contains(term)
                    || a.Model.Contains(term)
                    || (a.Color != null && a.Color.Contains(term))
                    || (a.Amenities != null && a.Amenities.Contains(term))
                    || (a.InsuranceDetails != null && a.InsuranceDetails.Contains(term))
                    || (a.DriverName != null && a.DriverName.Contains(term))
                    || (a.DriverContact != null && a.DriverContact.Contains(term))
                    || (a.MaintenanceStatus != null && a.MaintenanceStatus.Contains(term)));
            }

            // Get total count before pagination
            var totalCount = await query.CountAsync();

            // Apply sorting
            query = sortColumn?.ToLowerInvariant() switch
            {
                "make" => isDescending
                    ? query.OrderByDescending(a => a.Make).ThenBy(a => a.LimousineId)
                    : query.OrderBy(a => a.Make).ThenBy(a => a.LimousineId),
                "model" => isDescending
                    ? query.OrderByDescending(a => a.Model).ThenBy(a => a.LimousineId)
                    : query.OrderBy(a => a.Model).ThenBy(a => a.LimousineId),
                "year" => isDescending
                    ? query.OrderByDescending(a => a.Year).ThenBy(a => a.LimousineId)
                    : query.OrderBy(a => a.Year).ThenBy(a => a.LimousineId),
                "color" => isDescending
                    ? query.OrderByDescending(a => a.Color).ThenBy(a => a.LimousineId)
                    : query.OrderBy(a => a.Color).ThenBy(a => a.LimousineId),
                "licenseplate" => isDescending
                    ? query.OrderByDescending(a => a.LicensePlate).ThenBy(a => a.LimousineId)
                    : query.OrderBy(a => a.LicensePlate).ThenBy(a => a.LimousineId),
                "seatingcapacity" => isDescending
                    ? query.OrderByDescending(a => a.SeatingCapacity).ThenBy(a => a.LimousineId)
                    : query.OrderBy(a => a.SeatingCapacity).ThenBy(a => a.LimousineId),
                "amenities" => isDescending
                    ? query.OrderByDescending(a => a.Amenities).ThenBy(a => a.LimousineId)
                    : query.OrderBy(a => a.Amenities).ThenBy(a => a.LimousineId),
                "insurancedetails" => isDescending
                    ? query.OrderByDescending(a => a.InsuranceDetails).ThenBy(a => a.LimousineId)
                    : query.OrderBy(a => a.InsuranceDetails).ThenBy(a => a.LimousineId),
                "drivername" => isDescending
                    ? query.OrderByDescending(a => a.DriverName).ThenBy(a => a.LimousineId)
                    : query.OrderBy(a => a.DriverName).ThenBy(a => a.LimousineId),
                "drivercontact" => isDescending
                    ? query.OrderByDescending(a => a.DriverContact).ThenBy(a => a.LimousineId)
                    : query.OrderBy(a => a.DriverContact).ThenBy(a => a.LimousineId),
                "maintenancestatus" => isDescending
                    ? query.OrderByDescending(a => a.MaintenanceStatus).ThenBy(a => a.LimousineId)
                    : query.OrderBy(a => a.MaintenanceStatus).ThenBy(a => a.LimousineId),
                "lastmaintenancedate" => isDescending
                    ? query.OrderByDescending(a => a.LastMaintenanceDate).ThenBy(a => a.LimousineId)
                    : query.OrderBy(a => a.LastMaintenanceDate).ThenBy(a => a.LimousineId),
                "purchasedate" => isDescending
                    ? query.OrderByDescending(a => a.PurchaseDate).ThenBy(a => a.LimousineId)
                    : query.OrderBy(a => a.PurchaseDate).ThenBy(a => a.LimousineId),
                "purchaseprice" => isDescending
                    ? query.OrderByDescending(a => a.PurchasePrice).ThenBy(a => a.LimousineId)
                    : query.OrderBy(a => a.PurchasePrice).ThenBy(a => a.LimousineId),
                "currentvalue" => isDescending
                    ? query.OrderByDescending(a => a.CurrentValue).ThenBy(a => a.LimousineId)
                    : query.OrderBy(a => a.CurrentValue).ThenBy(a => a.LimousineId),
                "isavailable" => isDescending
                    ? query.OrderByDescending(a => a.IsAvailable).ThenBy(a => a.LimousineId)
                    : query.OrderBy(a => a.IsAvailable).ThenBy(a => a.LimousineId),
                _ => query.OrderBy(a => a.LimousineId)  // Default sorting
            };

            // Apply pagination
            var items = await query
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            return (items, totalCount);
        }

        //Create
        public async Task<Limousine> AddAsync(Limousine limousine)
        {
            context.Limousines.Add(limousine);
            await context.SaveChangesAsync();
            return limousine;
        }

        //Update
        public async Task<Limousine> UpdateAsync(Limousine limousine)
        {
            var existingLimousine = await context.Limousines
                .FirstOrDefaultAsync(a => a.LimousineId == limousine.LimousineId)
                ?? throw new KeyNotFoundException($"Limousine with ID {limousine.LimousineId} not found");

            // Update the existing entity's properties
            context.Entry(existingLimousine).CurrentValues.SetValues(limousine);
            await context.SaveChangesAsync();

            return existingLimousine;
        }

        //Delete
        public async Task DeleteAsync(int id)
        {
            var limousine = await context.Limousines.FindAsync(id);
            if (limousine != null)
            {
                context.Limousines.Remove(limousine);
                await context.SaveChangesAsync();
            }
        }

    }
}
