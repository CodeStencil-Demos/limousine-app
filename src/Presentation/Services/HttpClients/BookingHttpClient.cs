namespace Presentation.Services.HttpClients
{
    public class BookingHttpClient(HttpClient httpClient, ILocalStorageService localStorage)
        : BaseHttpClient(httpClient, localStorage, "api/bookings"), IBookingService
    {
        public async Task<IEnumerable<BookingDto>> GetAllAsync() => 
            await base.GetAllAsync<BookingDto>();

        public async Task<BookingDto?> GetByIdAsync(int id) => 
            await base.GetByIdAsync<BookingDto>(id);

        public async Task<PaginatedResult<BookingDto>> GetPagedAsync(QueryParameters parameters) => 
            await base.GetPagedAsync<BookingDto>(parameters);

        public async Task<BookingDto> CreateAsync(BookingDto bookingDto) => 
            await base.CreateAsync(bookingDto);

        public async Task<BookingDto> UpdateAsync(BookingDto bookingDto) => 
            await base.UpdateAsync(bookingDto, bookingDto.BookingId);

        public new async Task DeleteAsync(int id)
        {
            await base.DeleteAsync(id);
        }
    }
}
