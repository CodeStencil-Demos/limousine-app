namespace Presentation.Services.HttpClients
{
    public class StateHttpClient(HttpClient httpClient, ILocalStorageService localStorage)
        : BaseHttpClient(httpClient, localStorage, "api/states"), IStateService
    {
        public async Task<IEnumerable<StateDto>> GetAllAsync() => 
            await base.GetAllAsync<StateDto>();

        public async Task<StateDto?> GetByIdAsync(int id) => 
            await base.GetByIdAsync<StateDto>(id);

        public async Task<PaginatedResult<StateDto>> GetPagedAsync(QueryParameters parameters) => 
            await base.GetPagedAsync<StateDto>(parameters);

        public async Task<StateDto> CreateAsync(StateDto stateDto) => 
            await base.CreateAsync(stateDto);

        public async Task<StateDto> UpdateAsync(StateDto stateDto) => 
            await base.UpdateAsync(stateDto, stateDto.StateId);

        public new async Task DeleteAsync(int id)
        {
            await base.DeleteAsync(id);
        }
    }
}
