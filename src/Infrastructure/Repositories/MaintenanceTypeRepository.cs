namespace Infrastructure.Repositories
{
    public class MaintenanceTypeRepository(LimousineAppContext context) : IMaintenanceTypeRepository
    {

        //GetAll
        public async Task<IEnumerable<MaintenanceType>> GetAllAsync()
        {
            return await context.MaintenanceTypes
                .ToListAsync();
        }

        //GetById
        public async Task<MaintenanceType?> GetByIdAsync(int id)
        {
            return await context.MaintenanceTypes
                .FirstOrDefaultAsync(a => a.MaintenanceTypeId == id);
        }

        //GetPaged
        public async Task<(IEnumerable<MaintenanceType> Items, int TotalCount)> GetPagedAsync(
            int pageNumber,
            int pageSize,
            string? searchTerm,
            string? sortColumn,
            bool isDescending)
        {
            var query = context.MaintenanceTypes
                .AsQueryable();

            // Apply Search Filtering
            if (!string.IsNullOrWhiteSpace(searchTerm))
            {
                var term = searchTerm.Trim();
                query = query.Where(a =>
                    a.Name.Contains(term)
                    || (a.Description != null && a.Description.Contains(term)));
            }

            // Get total count before pagination
            var totalCount = await query.CountAsync();

            // Apply sorting
            query = sortColumn?.ToLowerInvariant() switch
            {
                "name" => isDescending
                    ? query.OrderByDescending(a => a.Name).ThenBy(a => a.MaintenanceTypeId)
                    : query.OrderBy(a => a.Name).ThenBy(a => a.MaintenanceTypeId),
                "description" => isDescending
                    ? query.OrderByDescending(a => a.Description).ThenBy(a => a.MaintenanceTypeId)
                    : query.OrderBy(a => a.Description).ThenBy(a => a.MaintenanceTypeId),
                _ => query.OrderBy(a => a.MaintenanceTypeId)  // Default sorting
            };

            // Apply pagination
            var items = await query
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            return (items, totalCount);
        }

        //Create
        public async Task<MaintenanceType> AddAsync(MaintenanceType maintenancetype)
        {
            context.MaintenanceTypes.Add(maintenancetype);
            await context.SaveChangesAsync();
            return maintenancetype;
        }

        //Update
        public async Task<MaintenanceType> UpdateAsync(MaintenanceType maintenancetype)
        {
            var existingMaintenanceType = await context.MaintenanceTypes
                .FirstOrDefaultAsync(a => a.MaintenanceTypeId == maintenancetype.MaintenanceTypeId)
                ?? throw new KeyNotFoundException($"MaintenanceType with ID {maintenancetype.MaintenanceTypeId} not found");

            // Update the existing entity's properties
            context.Entry(existingMaintenanceType).CurrentValues.SetValues(maintenancetype);
            await context.SaveChangesAsync();

            return existingMaintenanceType;
        }

        //Delete
        public async Task DeleteAsync(int id)
        {
            var maintenancetype = await context.MaintenanceTypes.FindAsync(id);
            if (maintenancetype != null)
            {
                context.MaintenanceTypes.Remove(maintenancetype);
                await context.SaveChangesAsync();
            }
        }

    }
}
