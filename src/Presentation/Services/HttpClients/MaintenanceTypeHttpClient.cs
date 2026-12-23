namespace Presentation.Services.HttpClients
{
    public class MaintenanceTypeHttpClient(HttpClient httpClient, ILocalStorageService localStorage)
        : BaseHttpClient(httpClient, localStorage, "api/maintenancetypes"), IMaintenanceTypeService
    {
        public async Task<IEnumerable<MaintenanceTypeDto>> GetAllAsync() => 
            await base.GetAllAsync<MaintenanceTypeDto>();

        public async Task<MaintenanceTypeDto?> GetByIdAsync(int id) => 
            await base.GetByIdAsync<MaintenanceTypeDto>(id);

        public async Task<PaginatedResult<MaintenanceTypeDto>> GetPagedAsync(QueryParameters parameters) => 
            await base.GetPagedAsync<MaintenanceTypeDto>(parameters);

        public async Task<MaintenanceTypeDto> CreateAsync(MaintenanceTypeDto maintenancetypeDto) => 
            await base.CreateAsync(maintenancetypeDto);

        public async Task<MaintenanceTypeDto> UpdateAsync(MaintenanceTypeDto maintenancetypeDto) => 
            await base.UpdateAsync(maintenancetypeDto, maintenancetypeDto.MaintenanceTypeId);

        public new async Task DeleteAsync(int id)
        {
            await base.DeleteAsync(id);
        }
    }
}
