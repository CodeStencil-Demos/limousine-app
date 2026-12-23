namespace Infrastructure.Repositories
{
    public class ContractRepository(LimousineAppContext context) : IContractRepository
    {

        //GetAll
        public async Task<IEnumerable<Contract>> GetAllAsync()
        {
            return await context.Contracts
                .Include(a => a.Customer)
                .ToListAsync();
        }

        //GetById
        public async Task<Contract?> GetByIdAsync(int id)
        {
            return await context.Contracts
                .Include(a => a.Customer)
                .FirstOrDefaultAsync(a => a.ContractId == id);
        }

        //GetPaged
        public async Task<(IEnumerable<Contract> Items, int TotalCount)> GetPagedAsync(
            int pageNumber,
            int pageSize,
            string? searchTerm,
            string? sortColumn,
            bool isDescending)
        {
            var query = context.Contracts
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
                    ? query.OrderByDescending(a => a.Customer!.Name).ThenBy(a => a.ContractId)
                    : query.OrderBy(a => a.Customer!.Name).ThenBy(a => a.ContractId),
                "name" => isDescending
                    ? query.OrderByDescending(a => a.Name).ThenBy(a => a.ContractId)
                    : query.OrderBy(a => a.Name).ThenBy(a => a.ContractId),
                "description" => isDescending
                    ? query.OrderByDescending(a => a.Description).ThenBy(a => a.ContractId)
                    : query.OrderBy(a => a.Description).ThenBy(a => a.ContractId),
                _ => query.OrderBy(a => a.ContractId)  // Default sorting
            };

            // Apply pagination
            var items = await query
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            return (items, totalCount);
        }

        //Create
        public async Task<Contract> AddAsync(Contract contract)
        {
            context.Contracts.Add(contract);
            await context.SaveChangesAsync();
            return contract;
        }

        //Update
        public async Task<Contract> UpdateAsync(Contract contract)
        {
            var existingContract = await context.Contracts
                .FirstOrDefaultAsync(a => a.ContractId == contract.ContractId)
                ?? throw new KeyNotFoundException($"Contract with ID {contract.ContractId} not found");

            // Update the existing entity's properties
            context.Entry(existingContract).CurrentValues.SetValues(contract);
            await context.SaveChangesAsync();

            return existingContract;
        }

        //Delete
        public async Task DeleteAsync(int id)
        {
            var contract = await context.Contracts.FindAsync(id);
            if (contract != null)
            {
                context.Contracts.Remove(contract);
                await context.SaveChangesAsync();
            }
        }

    }
}
