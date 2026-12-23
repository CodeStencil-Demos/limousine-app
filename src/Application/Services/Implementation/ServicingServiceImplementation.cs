namespace Application.Services.Implementation
{
    public class ServicingServiceImplementation(
        IServicingRepository servicingRepository,
        IValidator<ServicingDto> validator)
        : IServicingService
    {
        private readonly IServicingRepository _servicingRepository = servicingRepository ?? throw new ArgumentNullException(nameof(servicingRepository));
        private readonly IValidator<ServicingDto> _validator = validator ?? throw new ArgumentNullException(nameof(validator));

        //GetAll
        public async Task<IEnumerable<ServicingDto>> GetAllAsync()
        {
            var servicings = await _servicingRepository.GetAllAsync();
            return servicings.ToDtos();
        }

        //GetById
        public async Task<ServicingDto?> GetByIdAsync(int id)
        {
            if (id <= 0)
            {
                throw new ArgumentException("Id must be greater than 0", nameof(id));
            }

            var servicing = await _servicingRepository.GetByIdAsync(id);
            return servicing?.ToDto();
        }

        //GetPaged
        public async Task<PaginatedResult<ServicingDto>> GetPagedAsync(QueryParameters parameters)
        {
            if (parameters == null)
            {
                throw new ArgumentNullException(nameof(parameters));
            }

            var result = await _servicingRepository.GetPagedAsync(
                parameters.PageNumber,
                parameters.PageSize,
                parameters.SearchTerm,
                parameters.SortColumn,
                parameters.IsDescending);

            return new PaginatedResult<ServicingDto>
            {
                Items = result.Items.ToDtos(),
                TotalCount = result.TotalCount,
                PageNumber = parameters.PageNumber,
                PageSize = parameters.PageSize
            };
        }

        //Create
        public async Task<ServicingDto> CreateAsync(ServicingDto servicingDto)
        {
            if (servicingDto == null)
            {
                throw new ArgumentNullException(nameof(servicingDto));
            }

            var validationResult = await _validator.ValidateAsync(servicingDto);
            if (!validationResult.IsValid)
            {
                throw new ValidationException(validationResult.Errors);
            }

            var servicing = servicingDto.ToEntity();
            var createdServicing = await _servicingRepository.AddAsync(servicing);
            return createdServicing.ToDto();
        }

        //Update
        public async Task<ServicingDto> UpdateAsync(ServicingDto servicingDto)
        {
            if (servicingDto == null)
            {
                throw new ArgumentNullException(nameof(servicingDto));
            }

            if (servicingDto.ServicingId <= 0)
            {
                throw new ArgumentException("Servicing Id must be greater than 0", nameof(servicingDto.ServicingId));
            }

            var validationResult = await _validator.ValidateAsync(servicingDto);
            if (!validationResult.IsValid)
            {
                throw new ValidationException(validationResult.Errors);
            }
            var existingServicing = await _servicingRepository.GetByIdAsync(servicingDto.ServicingId);
            if (existingServicing == null)
            {
                throw new KeyNotFoundException($"Servicing with ID {servicingDto.ServicingId} not found");
            }

            servicingDto.MapTo(existingServicing);
            var updatedServicing = await _servicingRepository.UpdateAsync(existingServicing);
            return updatedServicing.ToDto();
        }

        //Delete
        public async Task DeleteAsync(int id)
        {
            if (id <= 0)
            {
                throw new ArgumentException("Id must be greater than 0", nameof(id));
            }

            var servicing = await _servicingRepository.GetByIdAsync(id);
            if (servicing == null)
            {
                throw new KeyNotFoundException($"Servicing with ID {id} not found");
            }

            await _servicingRepository.DeleteAsync(id);
        }
    }
}

