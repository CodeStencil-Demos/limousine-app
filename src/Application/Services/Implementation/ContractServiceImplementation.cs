namespace Application.Services.Implementation
{
    public class ContractServiceImplementation(
        IContractRepository contractRepository,
        IValidator<ContractDto> validator)
        : IContractService
    {
        private readonly IContractRepository _contractRepository = contractRepository ?? throw new ArgumentNullException(nameof(contractRepository));
        private readonly IValidator<ContractDto> _validator = validator ?? throw new ArgumentNullException(nameof(validator));

        //GetAll
        public async Task<IEnumerable<ContractDto>> GetAllAsync()
        {
            var contracts = await _contractRepository.GetAllAsync();
            return contracts.ToDtos();
        }

        //GetById
        public async Task<ContractDto?> GetByIdAsync(int id)
        {
            if (id <= 0)
            {
                throw new ArgumentException("Id must be greater than 0", nameof(id));
            }

            var contract = await _contractRepository.GetByIdAsync(id);
            return contract?.ToDto();
        }

        //GetPaged
        public async Task<PaginatedResult<ContractDto>> GetPagedAsync(QueryParameters parameters)
        {
            if (parameters == null)
            {
                throw new ArgumentNullException(nameof(parameters));
            }

            var result = await _contractRepository.GetPagedAsync(
                parameters.PageNumber,
                parameters.PageSize,
                parameters.SearchTerm,
                parameters.SortColumn,
                parameters.IsDescending);

            return new PaginatedResult<ContractDto>
            {
                Items = result.Items.ToDtos(),
                TotalCount = result.TotalCount,
                PageNumber = parameters.PageNumber,
                PageSize = parameters.PageSize
            };
        }

        //Create
        public async Task<ContractDto> CreateAsync(ContractDto contractDto)
        {
            if (contractDto == null)
            {
                throw new ArgumentNullException(nameof(contractDto));
            }

            var validationResult = await _validator.ValidateAsync(contractDto);
            if (!validationResult.IsValid)
            {
                throw new ValidationException(validationResult.Errors);
            }

            var contract = contractDto.ToEntity();
            var createdContract = await _contractRepository.AddAsync(contract);
            return createdContract.ToDto();
        }

        //Update
        public async Task<ContractDto> UpdateAsync(ContractDto contractDto)
        {
            if (contractDto == null)
            {
                throw new ArgumentNullException(nameof(contractDto));
            }

            if (contractDto.ContractId <= 0)
            {
                throw new ArgumentException("Contract Id must be greater than 0", nameof(contractDto.ContractId));
            }

            var validationResult = await _validator.ValidateAsync(contractDto);
            if (!validationResult.IsValid)
            {
                throw new ValidationException(validationResult.Errors);
            }
            var existingContract = await _contractRepository.GetByIdAsync(contractDto.ContractId);
            if (existingContract == null)
            {
                throw new KeyNotFoundException($"Contract with ID {contractDto.ContractId} not found");
            }

            contractDto.MapTo(existingContract);
            var updatedContract = await _contractRepository.UpdateAsync(existingContract);
            return updatedContract.ToDto();
        }

        //Delete
        public async Task DeleteAsync(int id)
        {
            if (id <= 0)
            {
                throw new ArgumentException("Id must be greater than 0", nameof(id));
            }

            var contract = await _contractRepository.GetByIdAsync(id);
            if (contract == null)
            {
                throw new KeyNotFoundException($"Contract with ID {id} not found");
            }

            await _contractRepository.DeleteAsync(id);
        }
    }
}

