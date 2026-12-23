namespace Presentation.Services.HttpClients
{
    public class CustomerReviewHttpClient(HttpClient httpClient, ILocalStorageService localStorage)
        : BaseHttpClient(httpClient, localStorage, "api/customerreviews"), ICustomerReviewService
    {
        public async Task<IEnumerable<CustomerReviewDto>> GetAllAsync() => 
            await base.GetAllAsync<CustomerReviewDto>();

        public async Task<CustomerReviewDto?> GetByIdAsync(int id) => 
            await base.GetByIdAsync<CustomerReviewDto>(id);

        public async Task<PaginatedResult<CustomerReviewDto>> GetPagedAsync(QueryParameters parameters) => 
            await base.GetPagedAsync<CustomerReviewDto>(parameters);

        public async Task<CustomerReviewDto> CreateAsync(CustomerReviewDto customerreviewDto) => 
            await base.CreateAsync(customerreviewDto);

        public async Task<CustomerReviewDto> UpdateAsync(CustomerReviewDto customerreviewDto) => 
            await base.UpdateAsync(customerreviewDto, customerreviewDto.CustomerReviewId);

        public new async Task DeleteAsync(int id)
        {
            await base.DeleteAsync(id);
        }
    }
}
