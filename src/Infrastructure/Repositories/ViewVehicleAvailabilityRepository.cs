namespace Infrastructure.Repositories
{
    public class ViewVehicleAvailabilityRepository(LimousineAppContext context) : IViewVehicleAvailabilityRepository
    {

        //GetAll
        public async Task<IEnumerable<ViewVehicleAvailability>> GetAllAsync()
        {
            return await context.ViewVehicleAvailabilities
                .Include(a => a.Booking)
                .ToListAsync();
        }

        //GetById
        public async Task<ViewVehicleAvailability?> GetByIdAsync(int id)
        {
            return await context.ViewVehicleAvailabilities
                .Include(a => a.Booking)
                .FirstOrDefaultAsync(a => a.ViewVehicleAvailabilityId == id);
        }

        //GetPaged
        public async Task<(IEnumerable<ViewVehicleAvailability> Items, int TotalCount)> GetPagedAsync(
            int pageNumber,
            int pageSize,
            string? searchTerm,
            string? sortColumn,
            bool isDescending)
        {
            var query = context.ViewVehicleAvailabilities
                .Include(a => a.Booking)
                .AsQueryable();

            // Apply Search Filtering
            if (!string.IsNullOrWhiteSpace(searchTerm))
            {
                var term = searchTerm.Trim();
                query = query.Where(a =>
                    (a.Booking!.Name != null && a.Booking!.Name.Contains(term)));
            }

            // Get total count before pagination
            var totalCount = await query.CountAsync();

            // Apply sorting
            query = sortColumn?.ToLowerInvariant() switch
            {
                "bookingid" => isDescending
                    ? query.OrderByDescending(a => a.Booking!.Name).ThenBy(a => a.ViewVehicleAvailabilityId)
                    : query.OrderBy(a => a.Booking!.Name).ThenBy(a => a.ViewVehicleAvailabilityId),
                "availabilitydate" => isDescending
                    ? query.OrderByDescending(a => a.AvailabilityDate).ThenBy(a => a.ViewVehicleAvailabilityId)
                    : query.OrderBy(a => a.AvailabilityDate).ThenBy(a => a.ViewVehicleAvailabilityId),
                _ => query.OrderBy(a => a.ViewVehicleAvailabilityId)  // Default sorting
            };

            // Apply pagination
            var items = await query
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            return (items, totalCount);
        }

        //Create
        public async Task<ViewVehicleAvailability> AddAsync(ViewVehicleAvailability viewvehicleavailability)
        {
            context.ViewVehicleAvailabilities.Add(viewvehicleavailability);
            await context.SaveChangesAsync();
            return viewvehicleavailability;
        }

        //Update
        public async Task<ViewVehicleAvailability> UpdateAsync(ViewVehicleAvailability viewvehicleavailability)
        {
            var existingViewVehicleAvailability = await context.ViewVehicleAvailabilities
                .FirstOrDefaultAsync(a => a.ViewVehicleAvailabilityId == viewvehicleavailability.ViewVehicleAvailabilityId)
                ?? throw new KeyNotFoundException($"ViewVehicleAvailability with ID {viewvehicleavailability.ViewVehicleAvailabilityId} not found");

            // Update the existing entity's properties
            context.Entry(existingViewVehicleAvailability).CurrentValues.SetValues(viewvehicleavailability);
            await context.SaveChangesAsync();

            return existingViewVehicleAvailability;
        }

        //Delete
        public async Task DeleteAsync(int id)
        {
            var viewvehicleavailability = await context.ViewVehicleAvailabilities.FindAsync(id);
            if (viewvehicleavailability != null)
            {
                context.ViewVehicleAvailabilities.Remove(viewvehicleavailability);
                await context.SaveChangesAsync();
            }
        }

    }
}
