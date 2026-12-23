namespace Application.Services.Implementation
{
    public class DriverServiceImplementation(
        IDriverRepository driverRepository,
        IValidator<DriverDto> validator)
        : IDriverService
    {
        private readonly IDriverRepository _driverRepository = driverRepository ?? throw new ArgumentNullException(nameof(driverRepository));
        private readonly IValidator<DriverDto> _validator = validator ?? throw new ArgumentNullException(nameof(validator));

        //GetAll
        public async Task<IEnumerable<DriverDto>> GetAllAsync()
        {
            var drivers = await _driverRepository.GetAllAsync();
            return drivers.ToDtos();
        }

        //GetById
        public async Task<DriverDto?> GetByIdAsync(int id)
        {
            if (id <= 0)
            {
                throw new ArgumentException("Id must be greater than 0", nameof(id));
            }

            var driver = await _driverRepository.GetByIdAsync(id);
            return driver?.ToDto();
        }

        //GetPaged
        public async Task<PaginatedResult<DriverDto>> GetPagedAsync(QueryParameters parameters)
        {
            if (parameters == null)
            {
                throw new ArgumentNullException(nameof(parameters));
            }

            var result = await _driverRepository.GetPagedAsync(
                parameters.PageNumber,
                parameters.PageSize,
                parameters.SearchTerm,
                parameters.SortColumn,
                parameters.IsDescending);

            return new PaginatedResult<DriverDto>
            {
                Items = result.Items.ToDtos(),
                TotalCount = result.TotalCount,
                PageNumber = parameters.PageNumber,
                PageSize = parameters.PageSize
            };
        }

        //Create
        public async Task<DriverDto> CreateAsync(DriverDto driverDto)
        {
            if (driverDto == null)
            {
                throw new ArgumentNullException(nameof(driverDto));
            }

            var validationResult = await _validator.ValidateAsync(driverDto);
            if (!validationResult.IsValid)
            {
                throw new ValidationException(validationResult.Errors);
            }

            var driver = driverDto.ToEntity();
            var createdDriver = await _driverRepository.AddAsync(driver);
            return createdDriver.ToDto();
        }

        //Update
        public async Task<DriverDto> UpdateAsync(DriverDto driverDto)
        {
            if (driverDto == null)
            {
                throw new ArgumentNullException(nameof(driverDto));
            }

            if (driverDto.DriverId <= 0)
            {
                throw new ArgumentException("Driver Id must be greater than 0", nameof(driverDto.DriverId));
            }

            var validationResult = await _validator.ValidateAsync(driverDto);
            if (!validationResult.IsValid)
            {
                throw new ValidationException(validationResult.Errors);
            }
            var existingDriver = await _driverRepository.GetByIdAsync(driverDto.DriverId);
            if (existingDriver == null)
            {
                throw new KeyNotFoundException($"Driver with ID {driverDto.DriverId} not found");
            }

            driverDto.MapTo(existingDriver);
            var updatedDriver = await _driverRepository.UpdateAsync(existingDriver);
            return updatedDriver.ToDto();
        }

        //Delete
        public async Task DeleteAsync(int id)
        {
            if (id <= 0)
            {
                throw new ArgumentException("Id must be greater than 0", nameof(id));
            }

            var driver = await _driverRepository.GetByIdAsync(id);
            if (driver == null)
            {
                throw new KeyNotFoundException($"Driver with ID {id} not found");
            }

            await _driverRepository.DeleteAsync(id);
        }
    }
}

