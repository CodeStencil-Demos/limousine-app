namespace Infrastructure.Repositories
{
    public class PaymentMethodRepository(LimousineAppContext context) : IPaymentMethodRepository
    {

        //GetAll
        public async Task<IEnumerable<PaymentMethod>> GetAllAsync()
        {
            return await context.PaymentMethods
                .ToListAsync();
        }

        //GetById
        public async Task<PaymentMethod?> GetByIdAsync(int id)
        {
            return await context.PaymentMethods
                .FirstOrDefaultAsync(a => a.PaymentMethodId == id);
        }

        //GetPaged
        public async Task<(IEnumerable<PaymentMethod> Items, int TotalCount)> GetPagedAsync(
            int pageNumber,
            int pageSize,
            string? searchTerm,
            string? sortColumn,
            bool isDescending)
        {
            var query = context.PaymentMethods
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
                    ? query.OrderByDescending(a => a.Name).ThenBy(a => a.PaymentMethodId)
                    : query.OrderBy(a => a.Name).ThenBy(a => a.PaymentMethodId),
                "description" => isDescending
                    ? query.OrderByDescending(a => a.Description).ThenBy(a => a.PaymentMethodId)
                    : query.OrderBy(a => a.Description).ThenBy(a => a.PaymentMethodId),
                _ => query.OrderBy(a => a.PaymentMethodId)  // Default sorting
            };

            // Apply pagination
            var items = await query
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            return (items, totalCount);
        }

        //Create
        public async Task<PaymentMethod> AddAsync(PaymentMethod paymentmethod)
        {
            context.PaymentMethods.Add(paymentmethod);
            await context.SaveChangesAsync();
            return paymentmethod;
        }

        //Update
        public async Task<PaymentMethod> UpdateAsync(PaymentMethod paymentmethod)
        {
            var existingPaymentMethod = await context.PaymentMethods
                .FirstOrDefaultAsync(a => a.PaymentMethodId == paymentmethod.PaymentMethodId)
                ?? throw new KeyNotFoundException($"PaymentMethod with ID {paymentmethod.PaymentMethodId} not found");

            // Update the existing entity's properties
            context.Entry(existingPaymentMethod).CurrentValues.SetValues(paymentmethod);
            await context.SaveChangesAsync();

            return existingPaymentMethod;
        }

        //Delete
        public async Task DeleteAsync(int id)
        {
            var paymentmethod = await context.PaymentMethods.FindAsync(id);
            if (paymentmethod != null)
            {
                context.PaymentMethods.Remove(paymentmethod);
                await context.SaveChangesAsync();
            }
        }

    }
}
