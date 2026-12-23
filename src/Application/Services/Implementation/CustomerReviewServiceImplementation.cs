namespace Application.Services.Implementation
{
    public class CustomerReviewServiceImplementation(
        ICustomerReviewRepository customerreviewRepository,
        IValidator<CustomerReviewDto> validator)
        : ICustomerReviewService
    {
        private readonly ICustomerReviewRepository _customerreviewRepository = customerreviewRepository ?? throw new ArgumentNullException(nameof(customerreviewRepository));
        private readonly IValidator<CustomerReviewDto> _validator = validator ?? throw new ArgumentNullException(nameof(validator));

        //GetAll
        public async Task<IEnumerable<CustomerReviewDto>> GetAllAsync()
        {
            var customerreviews = await _customerreviewRepository.GetAllAsync();
            return customerreviews.ToDtos();
        }

        //GetById
        public async Task<CustomerReviewDto?> GetByIdAsync(int id)
        {
            if (id <= 0)
            {
                throw new ArgumentException("Id must be greater than 0", nameof(id));
            }

            var customerreview = await _customerreviewRepository.GetByIdAsync(id);
            return customerreview?.ToDto();
        }

        //GetPaged
        public async Task<PaginatedResult<CustomerReviewDto>> GetPagedAsync(QueryParameters parameters)
        {
            if (parameters == null)
            {
                throw new ArgumentNullException(nameof(parameters));
            }

            var result = await _customerreviewRepository.GetPagedAsync(
                parameters.PageNumber,
                parameters.PageSize,
                parameters.SearchTerm,
                parameters.SortColumn,
                parameters.IsDescending);

            return new PaginatedResult<CustomerReviewDto>
            {
                Items = result.Items.ToDtos(),
                TotalCount = result.TotalCount,
                PageNumber = parameters.PageNumber,
                PageSize = parameters.PageSize
            };
        }

        //Create
        public async Task<CustomerReviewDto> CreateAsync(CustomerReviewDto customerreviewDto)
        {
            if (customerreviewDto == null)
            {
                throw new ArgumentNullException(nameof(customerreviewDto));
            }

            var validationResult = await _validator.ValidateAsync(customerreviewDto);
            if (!validationResult.IsValid)
            {
                throw new ValidationException(validationResult.Errors);
            }

            var customerreview = customerreviewDto.ToEntity();
            var createdCustomerReview = await _customerreviewRepository.AddAsync(customerreview);
            return createdCustomerReview.ToDto();
        }

        //Update
        public async Task<CustomerReviewDto> UpdateAsync(CustomerReviewDto customerreviewDto)
        {
            if (customerreviewDto == null)
            {
                throw new ArgumentNullException(nameof(customerreviewDto));
            }

            if (customerreviewDto.CustomerReviewId <= 0)
            {
                throw new ArgumentException("CustomerReview Id must be greater than 0", nameof(customerreviewDto.CustomerReviewId));
            }

            var validationResult = await _validator.ValidateAsync(customerreviewDto);
            if (!validationResult.IsValid)
            {
                throw new ValidationException(validationResult.Errors);
            }
            var existingCustomerReview = await _customerreviewRepository.GetByIdAsync(customerreviewDto.CustomerReviewId);
            if (existingCustomerReview == null)
            {
                throw new KeyNotFoundException($"CustomerReview with ID {customerreviewDto.CustomerReviewId} not found");
            }

            customerreviewDto.MapTo(existingCustomerReview);
            var updatedCustomerReview = await _customerreviewRepository.UpdateAsync(existingCustomerReview);
            return updatedCustomerReview.ToDto();
        }

        //Delete
        public async Task DeleteAsync(int id)
        {
            if (id <= 0)
            {
                throw new ArgumentException("Id must be greater than 0", nameof(id));
            }

            var customerreview = await _customerreviewRepository.GetByIdAsync(id);
            if (customerreview == null)
            {
                throw new KeyNotFoundException($"CustomerReview with ID {id} not found");
            }

            await _customerreviewRepository.DeleteAsync(id);
        }
    }
}

