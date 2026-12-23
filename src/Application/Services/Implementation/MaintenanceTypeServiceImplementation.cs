namespace Application.Services.Implementation
{
    public class MaintenanceTypeServiceImplementation(
        IMaintenanceTypeRepository maintenancetypeRepository,
        IValidator<MaintenanceTypeDto> validator)
        : IMaintenanceTypeService
    {
        private readonly IMaintenanceTypeRepository _maintenancetypeRepository = maintenancetypeRepository ?? throw new ArgumentNullException(nameof(maintenancetypeRepository));
        private readonly IValidator<MaintenanceTypeDto> _validator = validator ?? throw new ArgumentNullException(nameof(validator));

        //GetAll
        public async Task<IEnumerable<MaintenanceTypeDto>> GetAllAsync()
        {
            var maintenancetypes = await _maintenancetypeRepository.GetAllAsync();
            return maintenancetypes.ToDtos();
        }

        //GetById
        public async Task<MaintenanceTypeDto?> GetByIdAsync(int id)
        {
            if (id <= 0)
            {
                throw new ArgumentException("Id must be greater than 0", nameof(id));
            }

            var maintenancetype = await _maintenancetypeRepository.GetByIdAsync(id);
            return maintenancetype?.ToDto();
        }

        //GetPaged
        public async Task<PaginatedResult<MaintenanceTypeDto>> GetPagedAsync(QueryParameters parameters)
        {
            if (parameters == null)
            {
                throw new ArgumentNullException(nameof(parameters));
            }

            var result = await _maintenancetypeRepository.GetPagedAsync(
                parameters.PageNumber,
                parameters.PageSize,
                parameters.SearchTerm,
                parameters.SortColumn,
                parameters.IsDescending);

            return new PaginatedResult<MaintenanceTypeDto>
            {
                Items = result.Items.ToDtos(),
                TotalCount = result.TotalCount,
                PageNumber = parameters.PageNumber,
                PageSize = parameters.PageSize
            };
        }

        //Create
        public async Task<MaintenanceTypeDto> CreateAsync(MaintenanceTypeDto maintenancetypeDto)
        {
            if (maintenancetypeDto == null)
            {
                throw new ArgumentNullException(nameof(maintenancetypeDto));
            }

            var validationResult = await _validator.ValidateAsync(maintenancetypeDto);
            if (!validationResult.IsValid)
            {
                throw new ValidationException(validationResult.Errors);
            }

            var maintenancetype = maintenancetypeDto.ToEntity();
            var createdMaintenanceType = await _maintenancetypeRepository.AddAsync(maintenancetype);
            return createdMaintenanceType.ToDto();
        }

        //Update
        public async Task<MaintenanceTypeDto> UpdateAsync(MaintenanceTypeDto maintenancetypeDto)
        {
            if (maintenancetypeDto == null)
            {
                throw new ArgumentNullException(nameof(maintenancetypeDto));
            }

            if (maintenancetypeDto.MaintenanceTypeId <= 0)
            {
                throw new ArgumentException("MaintenanceType Id must be greater than 0", nameof(maintenancetypeDto.MaintenanceTypeId));
            }

            var validationResult = await _validator.ValidateAsync(maintenancetypeDto);
            if (!validationResult.IsValid)
            {
                throw new ValidationException(validationResult.Errors);
            }
            var existingMaintenanceType = await _maintenancetypeRepository.GetByIdAsync(maintenancetypeDto.MaintenanceTypeId);
            if (existingMaintenanceType == null)
            {
                throw new KeyNotFoundException($"MaintenanceType with ID {maintenancetypeDto.MaintenanceTypeId} not found");
            }

            maintenancetypeDto.MapTo(existingMaintenanceType);
            var updatedMaintenanceType = await _maintenancetypeRepository.UpdateAsync(existingMaintenanceType);
            return updatedMaintenanceType.ToDto();
        }

        //Delete
        public async Task DeleteAsync(int id)
        {
            if (id <= 0)
            {
                throw new ArgumentException("Id must be greater than 0", nameof(id));
            }

            var maintenancetype = await _maintenancetypeRepository.GetByIdAsync(id);
            if (maintenancetype == null)
            {
                throw new KeyNotFoundException($"MaintenanceType with ID {id} not found");
            }

            await _maintenancetypeRepository.DeleteAsync(id);
        }
    }
}

