namespace Application.Services.Implementation
{
    public class TransactionRecordServiceImplementation(
        ITransactionRecordRepository transactionrecordRepository,
        IValidator<TransactionRecordDto> validator)
        : ITransactionRecordService
    {
        private readonly ITransactionRecordRepository _transactionrecordRepository = transactionrecordRepository ?? throw new ArgumentNullException(nameof(transactionrecordRepository));
        private readonly IValidator<TransactionRecordDto> _validator = validator ?? throw new ArgumentNullException(nameof(validator));

        //GetAll
        public async Task<IEnumerable<TransactionRecordDto>> GetAllAsync()
        {
            var transactionrecords = await _transactionrecordRepository.GetAllAsync();
            return transactionrecords.ToDtos();
        }

        //GetById
        public async Task<TransactionRecordDto?> GetByIdAsync(int id)
        {
            if (id <= 0)
            {
                throw new ArgumentException("Id must be greater than 0", nameof(id));
            }

            var transactionrecord = await _transactionrecordRepository.GetByIdAsync(id);
            return transactionrecord?.ToDto();
        }

        //GetPaged
        public async Task<PaginatedResult<TransactionRecordDto>> GetPagedAsync(QueryParameters parameters)
        {
            if (parameters == null)
            {
                throw new ArgumentNullException(nameof(parameters));
            }

            var result = await _transactionrecordRepository.GetPagedAsync(
                parameters.PageNumber,
                parameters.PageSize,
                parameters.SearchTerm,
                parameters.SortColumn,
                parameters.IsDescending);

            return new PaginatedResult<TransactionRecordDto>
            {
                Items = result.Items.ToDtos(),
                TotalCount = result.TotalCount,
                PageNumber = parameters.PageNumber,
                PageSize = parameters.PageSize
            };
        }

        //Create
        public async Task<TransactionRecordDto> CreateAsync(TransactionRecordDto transactionrecordDto)
        {
            if (transactionrecordDto == null)
            {
                throw new ArgumentNullException(nameof(transactionrecordDto));
            }

            var validationResult = await _validator.ValidateAsync(transactionrecordDto);
            if (!validationResult.IsValid)
            {
                throw new ValidationException(validationResult.Errors);
            }

            var transactionrecord = transactionrecordDto.ToEntity();
            var createdTransactionRecord = await _transactionrecordRepository.AddAsync(transactionrecord);
            return createdTransactionRecord.ToDto();
        }

        //Update
        public async Task<TransactionRecordDto> UpdateAsync(TransactionRecordDto transactionrecordDto)
        {
            if (transactionrecordDto == null)
            {
                throw new ArgumentNullException(nameof(transactionrecordDto));
            }

            if (transactionrecordDto.TransactionRecordId <= 0)
            {
                throw new ArgumentException("TransactionRecord Id must be greater than 0", nameof(transactionrecordDto.TransactionRecordId));
            }

            var validationResult = await _validator.ValidateAsync(transactionrecordDto);
            if (!validationResult.IsValid)
            {
                throw new ValidationException(validationResult.Errors);
            }
            var existingTransactionRecord = await _transactionrecordRepository.GetByIdAsync(transactionrecordDto.TransactionRecordId);
            if (existingTransactionRecord == null)
            {
                throw new KeyNotFoundException($"TransactionRecord with ID {transactionrecordDto.TransactionRecordId} not found");
            }

            transactionrecordDto.MapTo(existingTransactionRecord);
            var updatedTransactionRecord = await _transactionrecordRepository.UpdateAsync(existingTransactionRecord);
            return updatedTransactionRecord.ToDto();
        }

        //Delete
        public async Task DeleteAsync(int id)
        {
            if (id <= 0)
            {
                throw new ArgumentException("Id must be greater than 0", nameof(id));
            }

            var transactionrecord = await _transactionrecordRepository.GetByIdAsync(id);
            if (transactionrecord == null)
            {
                throw new KeyNotFoundException($"TransactionRecord with ID {id} not found");
            }

            await _transactionrecordRepository.DeleteAsync(id);
        }
    }
}

