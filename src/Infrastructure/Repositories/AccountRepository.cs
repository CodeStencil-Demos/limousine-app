namespace Infrastructure.Repositories
{
    public class AccountRepository(LimousineAppContext context) : IAccountRepository
    {

        //GetAll
        public async Task<IEnumerable<Account>> GetAllAsync()
        {
            return await context.Accounts
                .Include(a => a.Customer)
                .ToListAsync();
        }

        //GetById
        public async Task<Account?> GetByIdAsync(int id)
        {
            return await context.Accounts
                .Include(a => a.Customer)
                .FirstOrDefaultAsync(a => a.AccountId == id);
        }

        //GetPaged
        public async Task<(IEnumerable<Account> Items, int TotalCount)> GetPagedAsync(
            int pageNumber,
            int pageSize,
            string? searchTerm,
            string? sortColumn,
            bool isDescending)
        {
            var query = context.Accounts
                .Include(a => a.Customer)
                .AsQueryable();

            // Apply Search Filtering
            if (!string.IsNullOrWhiteSpace(searchTerm))
            {
                var term = searchTerm.Trim();
                query = query.Where(a =>
                    a.Name.Contains(term)
                    || (a.Description != null && a.Description.Contains(term))
                    || a.Customer!.Name.Contains(term));
            }

            // Get total count before pagination
            var totalCount = await query.CountAsync();

            // Apply sorting
            query = sortColumn?.ToLowerInvariant() switch
            {
                "customerid" => isDescending
                    ? query.OrderByDescending(a => a.Customer!.Name).ThenBy(a => a.AccountId)
                    : query.OrderBy(a => a.Customer!.Name).ThenBy(a => a.AccountId),
                "name" => isDescending
                    ? query.OrderByDescending(a => a.Name).ThenBy(a => a.AccountId)
                    : query.OrderBy(a => a.Name).ThenBy(a => a.AccountId),
                "description" => isDescending
                    ? query.OrderByDescending(a => a.Description).ThenBy(a => a.AccountId)
                    : query.OrderBy(a => a.Description).ThenBy(a => a.AccountId),
                _ => query.OrderBy(a => a.AccountId)  // Default sorting
            };

            // Apply pagination
            var items = await query
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            return (items, totalCount);
        }

        //Create
        public async Task<Account> AddAsync(Account account)
        {
            context.Accounts.Add(account);
            await context.SaveChangesAsync();
            return account;
        }

        //Update
        public async Task<Account> UpdateAsync(Account account)
        {
            var existingAccount = await context.Accounts
                .FirstOrDefaultAsync(a => a.AccountId == account.AccountId)
                ?? throw new KeyNotFoundException($"Account with ID {account.AccountId} not found");

            // Update the existing entity's properties
            context.Entry(existingAccount).CurrentValues.SetValues(account);
            await context.SaveChangesAsync();

            return existingAccount;
        }

        //Delete
        public async Task DeleteAsync(int id)
        {
            var account = await context.Accounts.FindAsync(id);
            if (account != null)
            {
                context.Accounts.Remove(account);
                await context.SaveChangesAsync();
            }
        }

    }
}
