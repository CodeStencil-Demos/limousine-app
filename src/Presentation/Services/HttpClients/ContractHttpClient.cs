namespace Presentation.Services.HttpClients
{
    public class ContractHttpClient(HttpClient httpClient, ILocalStorageService localStorage)
        : BaseHttpClient(httpClient, localStorage, "api/contracts"), IContractService
    {
        public async Task<IEnumerable<ContractDto>> GetAllAsync() => 
            await base.GetAllAsync<ContractDto>();

        public async Task<ContractDto?> GetByIdAsync(int id) => 
            await base.GetByIdAsync<ContractDto>(id);

        public async Task<PaginatedResult<ContractDto>> GetPagedAsync(QueryParameters parameters) => 
            await base.GetPagedAsync<ContractDto>(parameters);

        public async Task<ContractDto> CreateAsync(ContractDto contractDto) => 
            await base.CreateAsync(contractDto);

        public async Task<ContractDto> UpdateAsync(ContractDto contractDto) => 
            await base.UpdateAsync(contractDto, contractDto.ContractId);

        public new async Task DeleteAsync(int id)
        {
            await base.DeleteAsync(id);
        }
    }
}
