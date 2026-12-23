namespace Presentation.Services.HttpClients
{
    public class TransactionRecordHttpClient(HttpClient httpClient, ILocalStorageService localStorage)
        : BaseHttpClient(httpClient, localStorage, "api/transactionrecords"), ITransactionRecordService
    {
        public async Task<IEnumerable<TransactionRecordDto>> GetAllAsync() => 
            await base.GetAllAsync<TransactionRecordDto>();

        public async Task<TransactionRecordDto?> GetByIdAsync(int id) => 
            await base.GetByIdAsync<TransactionRecordDto>(id);

        public async Task<PaginatedResult<TransactionRecordDto>> GetPagedAsync(QueryParameters parameters) => 
            await base.GetPagedAsync<TransactionRecordDto>(parameters);

        public async Task<TransactionRecordDto> CreateAsync(TransactionRecordDto transactionrecordDto) => 
            await base.CreateAsync(transactionrecordDto);

        public async Task<TransactionRecordDto> UpdateAsync(TransactionRecordDto transactionrecordDto) => 
            await base.UpdateAsync(transactionrecordDto, transactionrecordDto.TransactionRecordId);

        public new async Task DeleteAsync(int id)
        {
            await base.DeleteAsync(id);
        }
    }
}
