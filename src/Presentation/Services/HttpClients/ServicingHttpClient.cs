namespace Presentation.Services.HttpClients
{
    public class ServicingHttpClient(HttpClient httpClient, ILocalStorageService localStorage)
        : BaseHttpClient(httpClient, localStorage, "api/servicings"), IServicingService
    {
        public async Task<IEnumerable<ServicingDto>> GetAllAsync() => 
            await base.GetAllAsync<ServicingDto>();

        public async Task<ServicingDto?> GetByIdAsync(int id) => 
            await base.GetByIdAsync<ServicingDto>(id);

        public async Task<PaginatedResult<ServicingDto>> GetPagedAsync(QueryParameters parameters) => 
            await base.GetPagedAsync<ServicingDto>(parameters);

        public async Task<ServicingDto> CreateAsync(ServicingDto servicingDto) => 
            await base.CreateAsync(servicingDto);

        public async Task<ServicingDto> UpdateAsync(ServicingDto servicingDto) => 
            await base.UpdateAsync(servicingDto, servicingDto.ServicingId);

        public new async Task DeleteAsync(int id)
        {
            await base.DeleteAsync(id);
        }
    }
}
