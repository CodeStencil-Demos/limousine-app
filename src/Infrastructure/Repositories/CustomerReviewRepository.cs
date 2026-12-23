namespace Infrastructure.Repositories
{
    public class CustomerReviewRepository(LimousineAppContext context) : ICustomerReviewRepository
    {

        //GetAll
        public async Task<IEnumerable<CustomerReview>> GetAllAsync()
        {
            return await context.CustomerReviews
                .Include(a => a.Customer)
                .Include(a => a.Booking)
                .ToListAsync();
        }

        //GetById
        public async Task<CustomerReview?> GetByIdAsync(int id)
        {
            return await context.CustomerReviews
                .Include(a => a.Customer)
                .Include(a => a.Booking)
                .FirstOrDefaultAsync(a => a.CustomerReviewId == id);
        }

        //GetPaged
        public async Task<(IEnumerable<CustomerReview> Items, int TotalCount)> GetPagedAsync(
            int pageNumber,
            int pageSize,
            string? searchTerm,
            string? sortColumn,
            bool isDescending)
        {
            var query = context.CustomerReviews
                .Include(a => a.Customer)
                .Include(a => a.Booking)
                .AsQueryable();

            // Apply Search Filtering
            if (!string.IsNullOrWhiteSpace(searchTerm))
            {
                var term = searchTerm.Trim();
                query = query.Where(a =>
                    (a.Comments != null && a.Comments.Contains(term))
                    || a.Customer!.Name.Contains(term)
                    || (a.Booking!.Name != null && a.Booking!.Name.Contains(term)));
            }

            // Get total count before pagination
            var totalCount = await query.CountAsync();

            // Apply sorting
            query = sortColumn?.ToLowerInvariant() switch
            {
                "customerid" => isDescending
                    ? query.OrderByDescending(a => a.Customer!.Name).ThenBy(a => a.CustomerReviewId)
                    : query.OrderBy(a => a.Customer!.Name).ThenBy(a => a.CustomerReviewId),
                "bookingid" => isDescending
                    ? query.OrderByDescending(a => a.Booking!.Name).ThenBy(a => a.CustomerReviewId)
                    : query.OrderBy(a => a.Booking!.Name).ThenBy(a => a.CustomerReviewId),
                "rating" => isDescending
                    ? query.OrderByDescending(a => a.Rating).ThenBy(a => a.CustomerReviewId)
                    : query.OrderBy(a => a.Rating).ThenBy(a => a.CustomerReviewId),
                "comments" => isDescending
                    ? query.OrderByDescending(a => a.Comments).ThenBy(a => a.CustomerReviewId)
                    : query.OrderBy(a => a.Comments).ThenBy(a => a.CustomerReviewId),
                "reviewdate" => isDescending
                    ? query.OrderByDescending(a => a.ReviewDate).ThenBy(a => a.CustomerReviewId)
                    : query.OrderBy(a => a.ReviewDate).ThenBy(a => a.CustomerReviewId),
                _ => query.OrderBy(a => a.CustomerReviewId)  // Default sorting
            };

            // Apply pagination
            var items = await query
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            return (items, totalCount);
        }

        //Create
        public async Task<CustomerReview> AddAsync(CustomerReview customerreview)
        {
            context.CustomerReviews.Add(customerreview);
            await context.SaveChangesAsync();
            return customerreview;
        }

        //Update
        public async Task<CustomerReview> UpdateAsync(CustomerReview customerreview)
        {
            var existingCustomerReview = await context.CustomerReviews
                .FirstOrDefaultAsync(a => a.CustomerReviewId == customerreview.CustomerReviewId)
                ?? throw new KeyNotFoundException($"CustomerReview with ID {customerreview.CustomerReviewId} not found");

            // Update the existing entity's properties
            context.Entry(existingCustomerReview).CurrentValues.SetValues(customerreview);
            await context.SaveChangesAsync();

            return existingCustomerReview;
        }

        //Delete
        public async Task DeleteAsync(int id)
        {
            var customerreview = await context.CustomerReviews.FindAsync(id);
            if (customerreview != null)
            {
                context.CustomerReviews.Remove(customerreview);
                await context.SaveChangesAsync();
            }
        }

    }
}
