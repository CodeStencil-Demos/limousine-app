namespace Application.Services.Implementation
{
    public class LimousineServiceImplementation(
        ILimousineRepository limousineRepository,
        IValidator<LimousineDto> validator)
        : ILimousineService
    {
        private readonly ILimousineRepository _limousineRepository = limousineRepository ?? throw new ArgumentNullException(nameof(limousineRepository));
        private readonly IValidator<LimousineDto> _validator = validator ?? throw new ArgumentNullException(nameof(validator));

        //GetAll
        public async Task<IEnumerable<LimousineDto>> GetAllAsync()
        {
            var limousines = await _limousineRepository.GetAllAsync();
            return limousines.ToDtos();
        }

        //GetById
        public async Task<LimousineDto?> GetByIdAsync(int id)
        {
            if (id <= 0)
            {
                throw new ArgumentException("Id must be greater than 0", nameof(id));
            }

            var limousine = await _limousineRepository.GetByIdAsync(id);
            return limousine?.ToDto();
        }

        //GetPaged
        public async Task<PaginatedResult<LimousineDto>> GetPagedAsync(QueryParameters parameters)
        {
            if (parameters == null)
            {
                throw new ArgumentNullException(nameof(parameters));
            }

            var result = await _limousineRepository.GetPagedAsync(
                parameters.PageNumber,
                parameters.PageSize,
                parameters.SearchTerm,
                parameters.SortColumn,
                parameters.IsDescending);

            return new PaginatedResult<LimousineDto>
            {
                Items = result.Items.ToDtos(),
                TotalCount = result.TotalCount,
                PageNumber = parameters.PageNumber,
                PageSize = parameters.PageSize
            };
        }

        //Create
        public async Task<LimousineDto> CreateAsync(LimousineDto limousineDto)
        {
            if (limousineDto == null)
            {
                throw new ArgumentNullException(nameof(limousineDto));
            }

            var validationResult = await _validator.ValidateAsync(limousineDto);
            if (!validationResult.IsValid)
            {
                throw new ValidationException(validationResult.Errors);
            }

            var limousine = limousineDto.ToEntity();
            var createdLimousine = await _limousineRepository.AddAsync(limousine);
            return createdLimousine.ToDto();
        }

        //Update
        public async Task<LimousineDto> UpdateAsync(LimousineDto limousineDto)
        {
            if (limousineDto == null)
            {
                throw new ArgumentNullException(nameof(limousineDto));
            }

            if (limousineDto.LimousineId <= 0)
            {
                throw new ArgumentException("Limousine Id must be greater than 0", nameof(limousineDto.LimousineId));
            }

            var validationResult = await _validator.ValidateAsync(limousineDto);
            if (!validationResult.IsValid)
            {
                throw new ValidationException(validationResult.Errors);
            }
            var existingLimousine = await _limousineRepository.GetByIdAsync(limousineDto.LimousineId);
            if (existingLimousine == null)
            {
                throw new KeyNotFoundException($"Limousine with ID {limousineDto.LimousineId} not found");
            }

            limousineDto.MapTo(existingLimousine);
            var updatedLimousine = await _limousineRepository.UpdateAsync(existingLimousine);
            return updatedLimousine.ToDto();
        }

        //Delete
        public async Task DeleteAsync(int id)
        {
            if (id <= 0)
            {
                throw new ArgumentException("Id must be greater than 0", nameof(id));
            }

            var limousine = await _limousineRepository.GetByIdAsync(id);
            if (limousine == null)
            {
                throw new KeyNotFoundException($"Limousine with ID {id} not found");
            }

            await _limousineRepository.DeleteAsync(id);
        }
    }
}

