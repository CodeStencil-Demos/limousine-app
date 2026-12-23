namespace Infrastructure.Repositories
{
    public class ServicingRepository(LimousineAppContext context) : IServicingRepository
    {

        //GetAll
        public async Task<IEnumerable<Servicing>> GetAllAsync()
        {
            return await context.Servicings
                .Include(a => a.Limousine)
                .Include(a => a.MaintenanceType)
                .ToListAsync();
        }

        //GetById
        public async Task<Servicing?> GetByIdAsync(int id)
        {
            return await context.Servicings
                .Include(a => a.Limousine)
                .Include(a => a.MaintenanceType)
                .FirstOrDefaultAsync(a => a.ServicingId == id);
        }

        //GetPaged
        public async Task<(IEnumerable<Servicing> Items, int TotalCount)> GetPagedAsync(
            int pageNumber,
            int pageSize,
            string? searchTerm,
            string? sortColumn,
            bool isDescending)
        {
            var query = context.Servicings
                .Include(a => a.Limousine)
                .Include(a => a.MaintenanceType)
                .AsQueryable();

            // Apply Search Filtering
            if (!string.IsNullOrWhiteSpace(searchTerm))
            {
                var term = searchTerm.Trim();
                query = query.Where(a =>
                    a.Limousine!.LicensePlate.Contains(term)
                    || a.MaintenanceType!.Name.Contains(term));
            }

            // Get total count before pagination
            var totalCount = await query.CountAsync();

            // Apply sorting
            query = sortColumn?.ToLowerInvariant() switch
            {
                "limousineid" => isDescending
                    ? query.OrderByDescending(a => a.Limousine!.LicensePlate).ThenBy(a => a.ServicingId)
                    : query.OrderBy(a => a.Limousine!.LicensePlate).ThenBy(a => a.ServicingId),
                "maintenancetypeid" => isDescending
                    ? query.OrderByDescending(a => a.MaintenanceType!.Name).ThenBy(a => a.ServicingId)
                    : query.OrderBy(a => a.MaintenanceType!.Name).ThenBy(a => a.ServicingId),
                "date" => isDescending
                    ? query.OrderByDescending(a => a.Date).ThenBy(a => a.ServicingId)
                    : query.OrderBy(a => a.Date).ThenBy(a => a.ServicingId),
                _ => query.OrderBy(a => a.ServicingId)  // Default sorting
            };

            // Apply pagination
            var items = await query
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            return (items, totalCount);
        }

        //Create
        public async Task<Servicing> AddAsync(Servicing servicing)
        {
            context.Servicings.Add(servicing);
            await context.SaveChangesAsync();
            return servicing;
        }

        //Update
        public async Task<Servicing> UpdateAsync(Servicing servicing)
        {
            var existingServicing = await context.Servicings
                .FirstOrDefaultAsync(a => a.ServicingId == servicing.ServicingId)
                ?? throw new KeyNotFoundException($"Servicing with ID {servicing.ServicingId} not found");

            // Update the existing entity's properties
            context.Entry(existingServicing).CurrentValues.SetValues(servicing);
            await context.SaveChangesAsync();

            return existingServicing;
        }

        //Delete
        public async Task DeleteAsync(int id)
        {
            var servicing = await context.Servicings.FindAsync(id);
            if (servicing != null)
            {
                context.Servicings.Remove(servicing);
                await context.SaveChangesAsync();
            }
        }

    }
}
