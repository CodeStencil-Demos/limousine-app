namespace Application.Services.Implementation
{
    public class BookingServiceImplementation(
        IBookingRepository bookingRepository,
        IValidator<BookingDto> validator)
        : IBookingService
    {
        private readonly IBookingRepository _bookingRepository = bookingRepository ?? throw new ArgumentNullException(nameof(bookingRepository));
        private readonly IValidator<BookingDto> _validator = validator ?? throw new ArgumentNullException(nameof(validator));

        //GetAll
        public async Task<IEnumerable<BookingDto>> GetAllAsync()
        {
            var bookings = await _bookingRepository.GetAllAsync();
            return bookings.ToDtos();
        }

        //GetById
        public async Task<BookingDto?> GetByIdAsync(int id)
        {
            if (id <= 0)
            {
                throw new ArgumentException("Id must be greater than 0", nameof(id));
            }

            var booking = await _bookingRepository.GetByIdAsync(id);
            return booking?.ToDto();
        }

        //GetPaged
        public async Task<PaginatedResult<BookingDto>> GetPagedAsync(QueryParameters parameters)
        {
            if (parameters == null)
            {
                throw new ArgumentNullException(nameof(parameters));
            }

            var result = await _bookingRepository.GetPagedAsync(
                parameters.PageNumber,
                parameters.PageSize,
                parameters.SearchTerm,
                parameters.SortColumn,
                parameters.IsDescending);

            return new PaginatedResult<BookingDto>
            {
                Items = result.Items.ToDtos(),
                TotalCount = result.TotalCount,
                PageNumber = parameters.PageNumber,
                PageSize = parameters.PageSize
            };
        }

        //Create
        public async Task<BookingDto> CreateAsync(BookingDto bookingDto)
        {
            if (bookingDto == null)
            {
                throw new ArgumentNullException(nameof(bookingDto));
            }

            var validationResult = await _validator.ValidateAsync(bookingDto);
            if (!validationResult.IsValid)
            {
                throw new ValidationException(validationResult.Errors);
            }

            var booking = bookingDto.ToEntity();
            var createdBooking = await _bookingRepository.AddAsync(booking);
            return createdBooking.ToDto();
        }

        //Update
        public async Task<BookingDto> UpdateAsync(BookingDto bookingDto)
        {
            if (bookingDto == null)
            {
                throw new ArgumentNullException(nameof(bookingDto));
            }

            if (bookingDto.BookingId <= 0)
            {
                throw new ArgumentException("Booking Id must be greater than 0", nameof(bookingDto.BookingId));
            }

            var validationResult = await _validator.ValidateAsync(bookingDto);
            if (!validationResult.IsValid)
            {
                throw new ValidationException(validationResult.Errors);
            }
            var existingBooking = await _bookingRepository.GetByIdAsync(bookingDto.BookingId);
            if (existingBooking == null)
            {
                throw new KeyNotFoundException($"Booking with ID {bookingDto.BookingId} not found");
            }

            bookingDto.MapTo(existingBooking);
            var updatedBooking = await _bookingRepository.UpdateAsync(existingBooking);
            return updatedBooking.ToDto();
        }

        //Delete
        public async Task DeleteAsync(int id)
        {
            if (id <= 0)
            {
                throw new ArgumentException("Id must be greater than 0", nameof(id));
            }

            var booking = await _bookingRepository.GetByIdAsync(id);
            if (booking == null)
            {
                throw new KeyNotFoundException($"Booking with ID {id} not found");
            }

            await _bookingRepository.DeleteAsync(id);
        }
    }
}

