namespace Presentation.Services.HttpClients
{
    public class ViewVehicleAvailabilityHttpClient(HttpClient httpClient, ILocalStorageService localStorage)
        : BaseHttpClient(httpClient, localStorage, "api/viewvehicleavailabilities"), IViewVehicleAvailabilityService
    {
        public async Task<IEnumerable<ViewVehicleAvailabilityDto>> GetAllAsync() => 
            await base.GetAllAsync<ViewVehicleAvailabilityDto>();

        public async Task<ViewVehicleAvailabilityDto?> GetByIdAsync(int id) => 
            await base.GetByIdAsync<ViewVehicleAvailabilityDto>(id);

        public async Task<PaginatedResult<ViewVehicleAvailabilityDto>> GetPagedAsync(QueryParameters parameters) => 
            await base.GetPagedAsync<ViewVehicleAvailabilityDto>(parameters);

        public async Task<ViewVehicleAvailabilityDto> CreateAsync(ViewVehicleAvailabilityDto viewvehicleavailabilityDto) => 
            await base.CreateAsync(viewvehicleavailabilityDto);

        public async Task<ViewVehicleAvailabilityDto> UpdateAsync(ViewVehicleAvailabilityDto viewvehicleavailabilityDto) => 
            await base.UpdateAsync(viewvehicleavailabilityDto, viewvehicleavailabilityDto.ViewVehicleAvailabilityId);

        public new async Task DeleteAsync(int id)
        {
            await base.DeleteAsync(id);
        }
    }
}
