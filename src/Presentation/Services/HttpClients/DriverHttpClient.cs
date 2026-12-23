namespace Presentation.Services.HttpClients
{
    public class DriverHttpClient(HttpClient httpClient, ILocalStorageService localStorage)
        : BaseHttpClient(httpClient, localStorage, "api/drivers"), IDriverService
    {
        public async Task<IEnumerable<DriverDto>> GetAllAsync() => 
            await base.GetAllAsync<DriverDto>();

        public async Task<DriverDto?> GetByIdAsync(int id) => 
            await base.GetByIdAsync<DriverDto>(id);

        public async Task<PaginatedResult<DriverDto>> GetPagedAsync(QueryParameters parameters) => 
            await base.GetPagedAsync<DriverDto>(parameters);

        public async Task<DriverDto> CreateAsync(DriverDto driverDto) => 
            await base.CreateAsync(driverDto);

        public async Task<DriverDto> UpdateAsync(DriverDto driverDto) => 
            await base.UpdateAsync(driverDto, driverDto.DriverId);

        public new async Task DeleteAsync(int id)
        {
            await base.DeleteAsync(id);
        }
    }
}
