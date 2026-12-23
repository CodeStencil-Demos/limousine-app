namespace Infrastructure.Repositories
{
    public class BookingRepository(LimousineAppContext context) : IBookingRepository
    {

        //GetAll
        public async Task<IEnumerable<Booking>> GetAllAsync()
        {
            return await context.Bookings
                .Include(a => a.Limousine)
                .Include(a => a.Customer)
                .Include(a => a.Driver)
                .Include(a => a.ServiceRate)
                .ToListAsync();
        }

        //GetById
        public async Task<Booking?> GetByIdAsync(int id)
        {
            return await context.Bookings
                .Include(a => a.Limousine)
                .Include(a => a.Customer)
                .Include(a => a.Driver)
                .Include(a => a.ServiceRate)
                .FirstOrDefaultAsync(a => a.BookingId == id);
        }

        //GetPaged
        public async Task<(IEnumerable<Booking> Items, int TotalCount)> GetPagedAsync(
            int pageNumber,
            int pageSize,
            string? searchTerm,
            string? sortColumn,
            bool isDescending)
        {
            var query = context.Bookings
                .Include(a => a.Limousine)
                .Include(a => a.Customer)
                .Include(a => a.Driver)
                .Include(a => a.ServiceRate)
                .AsQueryable();

            // Apply Search Filtering
            if (!string.IsNullOrWhiteSpace(searchTerm))
            {
                var term = searchTerm.Trim();
                query = query.Where(a =>
                    (a.Name != null && a.Name.Contains(term))
                    || (a.Description != null && a.Description.Contains(term))
                    || a.Limousine!.LicensePlate.Contains(term)
                    || a.Customer!.Name.Contains(term)
                    || a.Driver!.Name.Contains(term)
                    || a.ServiceRate!.ServiceType.Contains(term));
            }

            // Get total count before pagination
            var totalCount = await query.CountAsync();

            // Apply sorting
            query = sortColumn?.ToLowerInvariant() switch
            {
                "limousineid" => isDescending
                    ? query.OrderByDescending(a => a.Limousine!.LicensePlate).ThenBy(a => a.BookingId)
                    : query.OrderBy(a => a.Limousine!.LicensePlate).ThenBy(a => a.BookingId),
                "customerid" => isDescending
                    ? query.OrderByDescending(a => a.Customer!.Name).ThenBy(a => a.BookingId)
                    : query.OrderBy(a => a.Customer!.Name).ThenBy(a => a.BookingId),
                "driverid" => isDescending
                    ? query.OrderByDescending(a => a.Driver!.Name).ThenBy(a => a.BookingId)
                    : query.OrderBy(a => a.Driver!.Name).ThenBy(a => a.BookingId),
                "servicerateid" => isDescending
                    ? query.OrderByDescending(a => a.ServiceRate!.ServiceType).ThenBy(a => a.BookingId)
                    : query.OrderBy(a => a.ServiceRate!.ServiceType).ThenBy(a => a.BookingId),
                "name" => isDescending
                    ? query.OrderByDescending(a => a.Name).ThenBy(a => a.BookingId)
                    : query.OrderBy(a => a.Name).ThenBy(a => a.BookingId),
                "description" => isDescending
                    ? query.OrderByDescending(a => a.Description).ThenBy(a => a.BookingId)
                    : query.OrderBy(a => a.Description).ThenBy(a => a.BookingId),
                _ => query.OrderBy(a => a.BookingId)  // Default sorting
            };

            // Apply pagination
            var items = await query
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            return (items, totalCount);
        }

        //Create
        public async Task<Booking> AddAsync(Booking booking)
        {
            context.Bookings.Add(booking);
            await context.SaveChangesAsync();
            return booking;
        }

        //Update
        public async Task<Booking> UpdateAsync(Booking booking)
        {
            var existingBooking = await context.Bookings
                .FirstOrDefaultAsync(a => a.BookingId == booking.BookingId)
                ?? throw new KeyNotFoundException($"Booking with ID {booking.BookingId} not found");

            // Update the existing entity's properties
            context.Entry(existingBooking).CurrentValues.SetValues(booking);
            await context.SaveChangesAsync();

            return existingBooking;
        }

        //Delete
        public async Task DeleteAsync(int id)
        {
            var booking = await context.Bookings.FindAsync(id);
            if (booking != null)
            {
                context.Bookings.Remove(booking);
                await context.SaveChangesAsync();
            }
        }

    }
}
