namespace Application.Services.Implementation
{
    public class ViewVehicleAvailabilityServiceImplementation(
        IViewVehicleAvailabilityRepository viewvehicleavailabilityRepository,
        IValidator<ViewVehicleAvailabilityDto> validator)
        : IViewVehicleAvailabilityService
    {
        private readonly IViewVehicleAvailabilityRepository _viewvehicleavailabilityRepository = viewvehicleavailabilityRepository ?? throw new ArgumentNullException(nameof(viewvehicleavailabilityRepository));
        private readonly IValidator<ViewVehicleAvailabilityDto> _validator = validator ?? throw new ArgumentNullException(nameof(validator));

        //GetAll
        public async Task<IEnumerable<ViewVehicleAvailabilityDto>> GetAllAsync()
        {
            var viewvehicleavailabilities = await _viewvehicleavailabilityRepository.GetAllAsync();
            return viewvehicleavailabilities.ToDtos();
        }

        //GetById
        public async Task<ViewVehicleAvailabilityDto?> GetByIdAsync(int id)
        {
            if (id <= 0)
            {
                throw new ArgumentException("Id must be greater than 0", nameof(id));
            }

            var viewvehicleavailability = await _viewvehicleavailabilityRepository.GetByIdAsync(id);
            return viewvehicleavailability?.ToDto();
        }

        //GetPaged
        public async Task<PaginatedResult<ViewVehicleAvailabilityDto>> GetPagedAsync(QueryParameters parameters)
        {
            if (parameters == null)
            {
                throw new ArgumentNullException(nameof(parameters));
            }

            var result = await _viewvehicleavailabilityRepository.GetPagedAsync(
                parameters.PageNumber,
                parameters.PageSize,
                parameters.SearchTerm,
                parameters.SortColumn,
                parameters.IsDescending);

            return new PaginatedResult<ViewVehicleAvailabilityDto>
            {
                Items = result.Items.ToDtos(),
                TotalCount = result.TotalCount,
                PageNumber = parameters.PageNumber,
                PageSize = parameters.PageSize
            };
        }

        //Create
        public async Task<ViewVehicleAvailabilityDto> CreateAsync(ViewVehicleAvailabilityDto viewvehicleavailabilityDto)
        {
            if (viewvehicleavailabilityDto == null)
            {
                throw new ArgumentNullException(nameof(viewvehicleavailabilityDto));
            }

            var validationResult = await _validator.ValidateAsync(viewvehicleavailabilityDto);
            if (!validationResult.IsValid)
            {
                throw new ValidationException(validationResult.Errors);
            }

            var viewvehicleavailability = viewvehicleavailabilityDto.ToEntity();
            var createdViewVehicleAvailability = await _viewvehicleavailabilityRepository.AddAsync(viewvehicleavailability);
            return createdViewVehicleAvailability.ToDto();
        }

        //Update
        public async Task<ViewVehicleAvailabilityDto> UpdateAsync(ViewVehicleAvailabilityDto viewvehicleavailabilityDto)
        {
            if (viewvehicleavailabilityDto == null)
            {
                throw new ArgumentNullException(nameof(viewvehicleavailabilityDto));
            }

            if (viewvehicleavailabilityDto.ViewVehicleAvailabilityId <= 0)
            {
                throw new ArgumentException("ViewVehicleAvailability Id must be greater than 0", nameof(viewvehicleavailabilityDto.ViewVehicleAvailabilityId));
            }

            var validationResult = await _validator.ValidateAsync(viewvehicleavailabilityDto);
            if (!validationResult.IsValid)
            {
                throw new ValidationException(validationResult.Errors);
            }
            var existingViewVehicleAvailability = await _viewvehicleavailabilityRepository.GetByIdAsync(viewvehicleavailabilityDto.ViewVehicleAvailabilityId);
            if (existingViewVehicleAvailability == null)
            {
                throw new KeyNotFoundException($"ViewVehicleAvailability with ID {viewvehicleavailabilityDto.ViewVehicleAvailabilityId} not found");
            }

            viewvehicleavailabilityDto.MapTo(existingViewVehicleAvailability);
            var updatedViewVehicleAvailability = await _viewvehicleavailabilityRepository.UpdateAsync(existingViewVehicleAvailability);
            return updatedViewVehicleAvailability.ToDto();
        }

        //Delete
        public async Task DeleteAsync(int id)
        {
            if (id <= 0)
            {
                throw new ArgumentException("Id must be greater than 0", nameof(id));
            }

            var viewvehicleavailability = await _viewvehicleavailabilityRepository.GetByIdAsync(id);
            if (viewvehicleavailability == null)
            {
                throw new KeyNotFoundException($"ViewVehicleAvailability with ID {id} not found");
            }

            await _viewvehicleavailabilityRepository.DeleteAsync(id);
        }
    }
}

