namespace Presentation.Services.HttpClients
{
    public class ServiceRateHttpClient(HttpClient httpClient, ILocalStorageService localStorage)
        : BaseHttpClient(httpClient, localStorage, "api/servicerates"), IServiceRateService
    {
        public async Task<IEnumerable<ServiceRateDto>> GetAllAsync() => 
            await base.GetAllAsync<ServiceRateDto>();

        public async Task<ServiceRateDto?> GetByIdAsync(int id) => 
            await base.GetByIdAsync<ServiceRateDto>(id);

        public async Task<PaginatedResult<ServiceRateDto>> GetPagedAsync(QueryParameters parameters) => 
            await base.GetPagedAsync<ServiceRateDto>(parameters);

        public async Task<ServiceRateDto> CreateAsync(ServiceRateDto servicerateDto) => 
            await base.CreateAsync(servicerateDto);

        public async Task<ServiceRateDto> UpdateAsync(ServiceRateDto servicerateDto) => 
            await base.UpdateAsync(servicerateDto, servicerateDto.ServiceRateId);

        public new async Task DeleteAsync(int id)
        {
            await base.DeleteAsync(id);
        }
    }
}
