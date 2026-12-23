namespace Infrastructure.Repositories
{
    public class TransactionRecordRepository(LimousineAppContext context) : ITransactionRecordRepository
    {

        //GetAll
        public async Task<IEnumerable<TransactionRecord>> GetAllAsync()
        {
            return await context.TransactionRecords
                .Include(a => a.Account)
                .Include(a => a.PaymentMethod)
                .ToListAsync();
        }

        //GetById
        public async Task<TransactionRecord?> GetByIdAsync(int id)
        {
            return await context.TransactionRecords
                .Include(a => a.Account)
                .Include(a => a.PaymentMethod)
                .FirstOrDefaultAsync(a => a.TransactionRecordId == id);
        }

        //GetPaged
        public async Task<(IEnumerable<TransactionRecord> Items, int TotalCount)> GetPagedAsync(
            int pageNumber,
            int pageSize,
            string? searchTerm,
            string? sortColumn,
            bool isDescending)
        {
            var query = context.TransactionRecords
                .Include(a => a.Account)
                .Include(a => a.PaymentMethod)
                .AsQueryable();

            // Apply Search Filtering
            if (!string.IsNullOrWhiteSpace(searchTerm))
            {
                var term = searchTerm.Trim();
                query = query.Where(a =>
                    (a.Name != null && a.Name.Contains(term))
                    || (a.Description != null && a.Description.Contains(term))
                    || (a.OtherDetails != null && a.OtherDetails.Contains(term))
                    || a.Account!.Name.Contains(term)
                    || a.PaymentMethod!.Name.Contains(term));
            }

            // Get total count before pagination
            var totalCount = await query.CountAsync();

            // Apply sorting
            query = sortColumn?.ToLowerInvariant() switch
            {
                "accountid" => isDescending
                    ? query.OrderByDescending(a => a.Account!.Name).ThenBy(a => a.TransactionRecordId)
                    : query.OrderBy(a => a.Account!.Name).ThenBy(a => a.TransactionRecordId),
                "paymentmethodid" => isDescending
                    ? query.OrderByDescending(a => a.PaymentMethod!.Name).ThenBy(a => a.TransactionRecordId)
                    : query.OrderBy(a => a.PaymentMethod!.Name).ThenBy(a => a.TransactionRecordId),
                "name" => isDescending
                    ? query.OrderByDescending(a => a.Name).ThenBy(a => a.TransactionRecordId)
                    : query.OrderBy(a => a.Name).ThenBy(a => a.TransactionRecordId),
                "amount" => isDescending
                    ? query.OrderByDescending(a => a.Amount).ThenBy(a => a.TransactionRecordId)
                    : query.OrderBy(a => a.Amount).ThenBy(a => a.TransactionRecordId),
                "description" => isDescending
                    ? query.OrderByDescending(a => a.Description).ThenBy(a => a.TransactionRecordId)
                    : query.OrderBy(a => a.Description).ThenBy(a => a.TransactionRecordId),
                "otherdetails" => isDescending
                    ? query.OrderByDescending(a => a.OtherDetails).ThenBy(a => a.TransactionRecordId)
                    : query.OrderBy(a => a.OtherDetails).ThenBy(a => a.TransactionRecordId),
                _ => query.OrderBy(a => a.TransactionRecordId)  // Default sorting
            };

            // Apply pagination
            var items = await query
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            return (items, totalCount);
        }

        //Create
        public async Task<TransactionRecord> AddAsync(TransactionRecord transactionrecord)
        {
            context.TransactionRecords.Add(transactionrecord);
            await context.SaveChangesAsync();
            return transactionrecord;
        }

        //Update
        public async Task<TransactionRecord> UpdateAsync(TransactionRecord transactionrecord)
        {
            var existingTransactionRecord = await context.TransactionRecords
                .FirstOrDefaultAsync(a => a.TransactionRecordId == transactionrecord.TransactionRecordId)
                ?? throw new KeyNotFoundException($"TransactionRecord with ID {transactionrecord.TransactionRecordId} not found");

            // Update the existing entity's properties
            context.Entry(existingTransactionRecord).CurrentValues.SetValues(transactionrecord);
            await context.SaveChangesAsync();

            return existingTransactionRecord;
        }

        //Delete
        public async Task DeleteAsync(int id)
        {
            var transactionrecord = await context.TransactionRecords.FindAsync(id);
            if (transactionrecord != null)
            {
                context.TransactionRecords.Remove(transactionrecord);
                await context.SaveChangesAsync();
            }
        }

    }
}
