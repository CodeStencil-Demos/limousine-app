namespace Presentation.Services.HttpClients
{
    public class LimousineHttpClient(HttpClient httpClient, ILocalStorageService localStorage)
        : BaseHttpClient(httpClient, localStorage, "api/limousines"), ILimousineService
    {
        public async Task<IEnumerable<LimousineDto>> GetAllAsync() => 
            await base.GetAllAsync<LimousineDto>();

        public async Task<LimousineDto?> GetByIdAsync(int id) => 
            await base.GetByIdAsync<LimousineDto>(id);

        public async Task<PaginatedResult<LimousineDto>> GetPagedAsync(QueryParameters parameters) => 
            await base.GetPagedAsync<LimousineDto>(parameters);

        public async Task<LimousineDto> CreateAsync(LimousineDto limousineDto) => 
            await base.CreateAsync(limousineDto);

        public async Task<LimousineDto> UpdateAsync(LimousineDto limousineDto) => 
            await base.UpdateAsync(limousineDto, limousineDto.LimousineId);

        public new async Task DeleteAsync(int id)
        {
            await base.DeleteAsync(id);
        }
    }
}
