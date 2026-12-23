namespace Application.Services.Implementation
{
    public class ServiceRateServiceImplementation(
        IServiceRateRepository servicerateRepository,
        IValidator<ServiceRateDto> validator)
        : IServiceRateService
    {
        private readonly IServiceRateRepository _servicerateRepository = servicerateRepository ?? throw new ArgumentNullException(nameof(servicerateRepository));
        private readonly IValidator<ServiceRateDto> _validator = validator ?? throw new ArgumentNullException(nameof(validator));

        //GetAll
        public async Task<IEnumerable<ServiceRateDto>> GetAllAsync()
        {
            var servicerates = await _servicerateRepository.GetAllAsync();
            return servicerates.ToDtos();
        }

        //GetById
        public async Task<ServiceRateDto?> GetByIdAsync(int id)
        {
            if (id <= 0)
            {
                throw new ArgumentException("Id must be greater than 0", nameof(id));
            }

            var servicerate = await _servicerateRepository.GetByIdAsync(id);
            return servicerate?.ToDto();
        }

        //GetPaged
        public async Task<PaginatedResult<ServiceRateDto>> GetPagedAsync(QueryParameters parameters)
        {
            if (parameters == null)
            {
                throw new ArgumentNullException(nameof(parameters));
            }

            var result = await _servicerateRepository.GetPagedAsync(
                parameters.PageNumber,
                parameters.PageSize,
                parameters.SearchTerm,
                parameters.SortColumn,
                parameters.IsDescending);

            return new PaginatedResult<ServiceRateDto>
            {
                Items = result.Items.ToDtos(),
                TotalCount = result.TotalCount,
                PageNumber = parameters.PageNumber,
                PageSize = parameters.PageSize
            };
        }

        //Create
        public async Task<ServiceRateDto> CreateAsync(ServiceRateDto servicerateDto)
        {
            if (servicerateDto == null)
            {
                throw new ArgumentNullException(nameof(servicerateDto));
            }

            var validationResult = await _validator.ValidateAsync(servicerateDto);
            if (!validationResult.IsValid)
            {
                throw new ValidationException(validationResult.Errors);
            }

            var servicerate = servicerateDto.ToEntity();
            var createdServiceRate = await _servicerateRepository.AddAsync(servicerate);
            return createdServiceRate.ToDto();
        }

        //Update
        public async Task<ServiceRateDto> UpdateAsync(ServiceRateDto servicerateDto)
        {
            if (servicerateDto == null)
            {
                throw new ArgumentNullException(nameof(servicerateDto));
            }

            if (servicerateDto.ServiceRateId <= 0)
            {
                throw new ArgumentException("ServiceRate Id must be greater than 0", nameof(servicerateDto.ServiceRateId));
            }

            var validationResult = await _validator.ValidateAsync(servicerateDto);
            if (!validationResult.IsValid)
            {
                throw new ValidationException(validationResult.Errors);
            }
            var existingServiceRate = await _servicerateRepository.GetByIdAsync(servicerateDto.ServiceRateId);
            if (existingServiceRate == null)
            {
                throw new KeyNotFoundException($"ServiceRate with ID {servicerateDto.ServiceRateId} not found");
            }

            servicerateDto.MapTo(existingServiceRate);
            var updatedServiceRate = await _servicerateRepository.UpdateAsync(existingServiceRate);
            return updatedServiceRate.ToDto();
        }

        //Delete
        public async Task DeleteAsync(int id)
        {
            if (id <= 0)
            {
                throw new ArgumentException("Id must be greater than 0", nameof(id));
            }

            var servicerate = await _servicerateRepository.GetByIdAsync(id);
            if (servicerate == null)
            {
                throw new KeyNotFoundException($"ServiceRate with ID {id} not found");
            }

            await _servicerateRepository.DeleteAsync(id);
        }
    }
}

