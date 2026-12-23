namespace Application.Services.Implementation
{
    public class PaymentMethodServiceImplementation(
        IPaymentMethodRepository paymentmethodRepository,
        IValidator<PaymentMethodDto> validator)
        : IPaymentMethodService
    {
        private readonly IPaymentMethodRepository _paymentmethodRepository = paymentmethodRepository ?? throw new ArgumentNullException(nameof(paymentmethodRepository));
        private readonly IValidator<PaymentMethodDto> _validator = validator ?? throw new ArgumentNullException(nameof(validator));

        //GetAll
        public async Task<IEnumerable<PaymentMethodDto>> GetAllAsync()
        {
            var paymentmethods = await _paymentmethodRepository.GetAllAsync();
            return paymentmethods.ToDtos();
        }

        //GetById
        public async Task<PaymentMethodDto?> GetByIdAsync(int id)
        {
            if (id <= 0)
            {
                throw new ArgumentException("Id must be greater than 0", nameof(id));
            }

            var paymentmethod = await _paymentmethodRepository.GetByIdAsync(id);
            return paymentmethod?.ToDto();
        }

        //GetPaged
        public async Task<PaginatedResult<PaymentMethodDto>> GetPagedAsync(QueryParameters parameters)
        {
            if (parameters == null)
            {
                throw new ArgumentNullException(nameof(parameters));
            }

            var result = await _paymentmethodRepository.GetPagedAsync(
                parameters.PageNumber,
                parameters.PageSize,
                parameters.SearchTerm,
                parameters.SortColumn,
                parameters.IsDescending);

            return new PaginatedResult<PaymentMethodDto>
            {
                Items = result.Items.ToDtos(),
                TotalCount = result.TotalCount,
                PageNumber = parameters.PageNumber,
                PageSize = parameters.PageSize
            };
        }

        //Create
        public async Task<PaymentMethodDto> CreateAsync(PaymentMethodDto paymentmethodDto)
        {
            if (paymentmethodDto == null)
            {
                throw new ArgumentNullException(nameof(paymentmethodDto));
            }

            var validationResult = await _validator.ValidateAsync(paymentmethodDto);
            if (!validationResult.IsValid)
            {
                throw new ValidationException(validationResult.Errors);
            }

            var paymentmethod = paymentmethodDto.ToEntity();
            var createdPaymentMethod = await _paymentmethodRepository.AddAsync(paymentmethod);
            return createdPaymentMethod.ToDto();
        }

        //Update
        public async Task<PaymentMethodDto> UpdateAsync(PaymentMethodDto paymentmethodDto)
        {
            if (paymentmethodDto == null)
            {
                throw new ArgumentNullException(nameof(paymentmethodDto));
            }

            if (paymentmethodDto.PaymentMethodId <= 0)
            {
                throw new ArgumentException("PaymentMethod Id must be greater than 0", nameof(paymentmethodDto.PaymentMethodId));
            }

            var validationResult = await _validator.ValidateAsync(paymentmethodDto);
            if (!validationResult.IsValid)
            {
                throw new ValidationException(validationResult.Errors);
            }
            var existingPaymentMethod = await _paymentmethodRepository.GetByIdAsync(paymentmethodDto.PaymentMethodId);
            if (existingPaymentMethod == null)
            {
                throw new KeyNotFoundException($"PaymentMethod with ID {paymentmethodDto.PaymentMethodId} not found");
            }

            paymentmethodDto.MapTo(existingPaymentMethod);
            var updatedPaymentMethod = await _paymentmethodRepository.UpdateAsync(existingPaymentMethod);
            return updatedPaymentMethod.ToDto();
        }

        //Delete
        public async Task DeleteAsync(int id)
        {
            if (id <= 0)
            {
                throw new ArgumentException("Id must be greater than 0", nameof(id));
            }

            var paymentmethod = await _paymentmethodRepository.GetByIdAsync(id);
            if (paymentmethod == null)
            {
                throw new KeyNotFoundException($"PaymentMethod with ID {id} not found");
            }

            await _paymentmethodRepository.DeleteAsync(id);
        }
    }
}

