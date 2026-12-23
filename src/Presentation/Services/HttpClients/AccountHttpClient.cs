namespace Presentation.Services.HttpClients
{
    public class AccountHttpClient(HttpClient httpClient, ILocalStorageService localStorage)
        : BaseHttpClient(httpClient, localStorage, "api/accounts"), IAccountService
    {
        public async Task<IEnumerable<AccountDto>> GetAllAsync() => 
            await base.GetAllAsync<AccountDto>();

        public async Task<AccountDto?> GetByIdAsync(int id) => 
            await base.GetByIdAsync<AccountDto>(id);

        public async Task<PaginatedResult<AccountDto>> GetPagedAsync(QueryParameters parameters) => 
            await base.GetPagedAsync<AccountDto>(parameters);

        public async Task<AccountDto> CreateAsync(AccountDto accountDto) => 
            await base.CreateAsync(accountDto);

        public async Task<AccountDto> UpdateAsync(AccountDto accountDto) => 
            await base.UpdateAsync(accountDto, accountDto.AccountId);

        public new async Task DeleteAsync(int id)
        {
            await base.DeleteAsync(id);
        }
    }
}
