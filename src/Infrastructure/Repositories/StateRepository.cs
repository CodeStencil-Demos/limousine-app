namespace Infrastructure.Repositories
{
    public class StateRepository(LimousineAppContext context) : IStateRepository
    {

        //GetAll
        public async Task<IEnumerable<State>> GetAllAsync()
        {
            return await context.States
                .ToListAsync();
        }

        //GetById
        public async Task<State?> GetByIdAsync(int id)
        {
            return await context.States
                .FirstOrDefaultAsync(a => a.StateId == id);
        }

        //GetPaged
        public async Task<(IEnumerable<State> Items, int TotalCount)> GetPagedAsync(
            int pageNumber,
            int pageSize,
            string? searchTerm,
            string? sortColumn,
            bool isDescending)
        {
            var query = context.States
                .AsQueryable();

            // Apply Search Filtering
            if (!string.IsNullOrWhiteSpace(searchTerm))
            {
                var term = searchTerm.Trim();
                query = query.Where(a =>
                    a.StateCode.Contains(term)
                    || a.StateName.Contains(term));
            }

            // Get total count before pagination
            var totalCount = await query.CountAsync();

            // Apply sorting
            query = sortColumn?.ToLowerInvariant() switch
            {
                "statecode" => isDescending
                    ? query.OrderByDescending(a => a.StateCode).ThenBy(a => a.StateId)
                    : query.OrderBy(a => a.StateCode).ThenBy(a => a.StateId),
                "statename" => isDescending
                    ? query.OrderByDescending(a => a.StateName).ThenBy(a => a.StateId)
                    : query.OrderBy(a => a.StateName).ThenBy(a => a.StateId),
                _ => query.OrderBy(a => a.StateId)  // Default sorting
            };

            // Apply pagination
            var items = await query
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            return (items, totalCount);
        }

        //Create
        public async Task<State> AddAsync(State state)
        {
            context.States.Add(state);
            await context.SaveChangesAsync();
            return state;
        }

        //Update
        public async Task<State> UpdateAsync(State state)
        {
            var existingState = await context.States
                .FirstOrDefaultAsync(a => a.StateId == state.StateId)
                ?? throw new KeyNotFoundException($"State with ID {state.StateId} not found");

            // Update the existing entity's properties
            context.Entry(existingState).CurrentValues.SetValues(state);
            await context.SaveChangesAsync();

            return existingState;
        }

        //Delete
        public async Task DeleteAsync(int id)
        {
            var state = await context.States.FindAsync(id);
            if (state != null)
            {
                context.States.Remove(state);
                await context.SaveChangesAsync();
            }
        }

    }
}
