namespace Presentation.Services.HttpClients
{
    public class PaymentMethodHttpClient(HttpClient httpClient, ILocalStorageService localStorage)
        : BaseHttpClient(httpClient, localStorage, "api/paymentmethods"), IPaymentMethodService
    {
        public async Task<IEnumerable<PaymentMethodDto>> GetAllAsync() => 
            await base.GetAllAsync<PaymentMethodDto>();

        public async Task<PaymentMethodDto?> GetByIdAsync(int id) => 
            await base.GetByIdAsync<PaymentMethodDto>(id);

        public async Task<PaginatedResult<PaymentMethodDto>> GetPagedAsync(QueryParameters parameters) => 
            await base.GetPagedAsync<PaymentMethodDto>(parameters);

        public async Task<PaymentMethodDto> CreateAsync(PaymentMethodDto paymentmethodDto) => 
            await base.CreateAsync(paymentmethodDto);

        public async Task<PaymentMethodDto> UpdateAsync(PaymentMethodDto paymentmethodDto) => 
            await base.UpdateAsync(paymentmethodDto, paymentmethodDto.PaymentMethodId);

        public new async Task DeleteAsync(int id)
        {
            await base.DeleteAsync(id);
        }
    }
}
