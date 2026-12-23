namespace Infrastructure.Repositories
{
    public class CustomerRepository(LimousineAppContext context) : ICustomerRepository
    {

        //GetAll
        public async Task<IEnumerable<Customer>> GetAllAsync()
        {
            return await context.Customers
                .Include(a => a.State)
                .ToListAsync();
        }

        //GetById
        public async Task<Customer?> GetByIdAsync(int id)
        {
            return await context.Customers
                .Include(a => a.State)
                .FirstOrDefaultAsync(a => a.CustomerId == id);
        }

        //GetPaged
        public async Task<(IEnumerable<Customer> Items, int TotalCount)> GetPagedAsync(
            int pageNumber,
            int pageSize,
            string? searchTerm,
            string? sortColumn,
            bool isDescending)
        {
            var query = context.Customers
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
                    || (a.Description != null && a.Description.Contains(term))
                    || (a.OtherDetails != null && a.OtherDetails.Contains(term))
                    || a.State!.StateName.Contains(term));
            }

            // Get total count before pagination
            var totalCount = await query.CountAsync();

            // Apply sorting
            query = sortColumn?.ToLowerInvariant() switch
            {
                "name" => isDescending
                    ? query.OrderByDescending(a => a.Name).ThenBy(a => a.CustomerId)
                    : query.OrderBy(a => a.Name).ThenBy(a => a.CustomerId),
                "addressline1" => isDescending
                    ? query.OrderByDescending(a => a.AddressLine1).ThenBy(a => a.CustomerId)
                    : query.OrderBy(a => a.AddressLine1).ThenBy(a => a.CustomerId),
                "addressline2" => isDescending
                    ? query.OrderByDescending(a => a.AddressLine2).ThenBy(a => a.CustomerId)
                    : query.OrderBy(a => a.AddressLine2).ThenBy(a => a.CustomerId),
                "city" => isDescending
                    ? query.OrderByDescending(a => a.City).ThenBy(a => a.CustomerId)
                    : query.OrderBy(a => a.City).ThenBy(a => a.CustomerId),
                "stateid" => isDescending
                    ? query.OrderByDescending(a => a.State!.StateName).ThenBy(a => a.CustomerId)
                    : query.OrderBy(a => a.State!.StateName).ThenBy(a => a.CustomerId),
                "zipcode" => isDescending
                    ? query.OrderByDescending(a => a.ZipCode).ThenBy(a => a.CustomerId)
                    : query.OrderBy(a => a.ZipCode).ThenBy(a => a.CustomerId),
                "phone" => isDescending
                    ? query.OrderByDescending(a => a.Phone).ThenBy(a => a.CustomerId)
                    : query.OrderBy(a => a.Phone).ThenBy(a => a.CustomerId),
                "description" => isDescending
                    ? query.OrderByDescending(a => a.Description).ThenBy(a => a.CustomerId)
                    : query.OrderBy(a => a.Description).ThenBy(a => a.CustomerId),
                "otherdetails" => isDescending
                    ? query.OrderByDescending(a => a.OtherDetails).ThenBy(a => a.CustomerId)
                    : query.OrderBy(a => a.OtherDetails).ThenBy(a => a.CustomerId),
                _ => query.OrderBy(a => a.CustomerId)  // Default sorting
            };

            // Apply pagination
            var items = await query
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            return (items, totalCount);
        }

        //Create
        public async Task<Customer> AddAsync(Customer customer)
        {
            context.Customers.Add(customer);
            await context.SaveChangesAsync();
            return customer;
        }

        //Update
        public async Task<Customer> UpdateAsync(Customer customer)
        {
            var existingCustomer = await context.Customers
                .FirstOrDefaultAsync(a => a.CustomerId == customer.CustomerId)
                ?? throw new KeyNotFoundException($"Customer with ID {customer.CustomerId} not found");

            // Update the existing entity's properties
            context.Entry(existingCustomer).CurrentValues.SetValues(customer);
            await context.SaveChangesAsync();

            return existingCustomer;
        }

        //Delete
        public async Task DeleteAsync(int id)
        {
            var customer = await context.Customers.FindAsync(id);
            if (customer != null)
            {
                context.Customers.Remove(customer);
                await context.SaveChangesAsync();
            }
        }

    }
}
