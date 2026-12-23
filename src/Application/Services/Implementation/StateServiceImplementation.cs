namespace Application.Services.Implementation
{
    public class StateServiceImplementation(
        IStateRepository stateRepository,
        IValidator<StateDto> validator)
        : IStateService
    {
        private readonly IStateRepository _stateRepository = stateRepository ?? throw new ArgumentNullException(nameof(stateRepository));
        private readonly IValidator<StateDto> _validator = validator ?? throw new ArgumentNullException(nameof(validator));

        //GetAll
        public async Task<IEnumerable<StateDto>> GetAllAsync()
        {
            var states = await _stateRepository.GetAllAsync();
            return states.ToDtos();
        }

        //GetById
        public async Task<StateDto?> GetByIdAsync(int id)
        {
            if (id <= 0)
            {
                throw new ArgumentException("Id must be greater than 0", nameof(id));
            }

            var state = await _stateRepository.GetByIdAsync(id);
            return state?.ToDto();
        }

        //GetPaged
        public async Task<PaginatedResult<StateDto>> GetPagedAsync(QueryParameters parameters)
        {
            if (parameters == null)
            {
                throw new ArgumentNullException(nameof(parameters));
            }

            var result = await _stateRepository.GetPagedAsync(
                parameters.PageNumber,
                parameters.PageSize,
                parameters.SearchTerm,
                parameters.SortColumn,
                parameters.IsDescending);

            return new PaginatedResult<StateDto>
            {
                Items = result.Items.ToDtos(),
                TotalCount = result.TotalCount,
                PageNumber = parameters.PageNumber,
                PageSize = parameters.PageSize
            };
        }

        //Create
        public async Task<StateDto> CreateAsync(StateDto stateDto)
        {
            if (stateDto == null)
            {
                throw new ArgumentNullException(nameof(stateDto));
            }

            var validationResult = await _validator.ValidateAsync(stateDto);
            if (!validationResult.IsValid)
            {
                throw new ValidationException(validationResult.Errors);
            }

            var state = stateDto.ToEntity();
            var createdState = await _stateRepository.AddAsync(state);
            return createdState.ToDto();
        }

        //Update
        public async Task<StateDto> UpdateAsync(StateDto stateDto)
        {
            if (stateDto == null)
            {
                throw new ArgumentNullException(nameof(stateDto));
            }

            if (stateDto.StateId <= 0)
            {
                throw new ArgumentException("State Id must be greater than 0", nameof(stateDto.StateId));
            }

            var validationResult = await _validator.ValidateAsync(stateDto);
            if (!validationResult.IsValid)
            {
                throw new ValidationException(validationResult.Errors);
            }
            var existingState = await _stateRepository.GetByIdAsync(stateDto.StateId);
            if (existingState == null)
            {
                throw new KeyNotFoundException($"State with ID {stateDto.StateId} not found");
            }

            stateDto.MapTo(existingState);
            var updatedState = await _stateRepository.UpdateAsync(existingState);
            return updatedState.ToDto();
        }

        //Delete
        public async Task DeleteAsync(int id)
        {
            if (id <= 0)
            {
                throw new ArgumentException("Id must be greater than 0", nameof(id));
            }

            var state = await _stateRepository.GetByIdAsync(id);
            if (state == null)
            {
                throw new KeyNotFoundException($"State with ID {id} not found");
            }

            await _stateRepository.DeleteAsync(id);
        }
    }
}

