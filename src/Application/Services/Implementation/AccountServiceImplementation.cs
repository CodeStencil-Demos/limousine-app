namespace Application.Services.Implementation
{
    public class AccountServiceImplementation(
        IAccountRepository accountRepository,
        IValidator<AccountDto> validator)
        : IAccountService
    {
        private readonly IAccountRepository _accountRepository = accountRepository ?? throw new ArgumentNullException(nameof(accountRepository));
        private readonly IValidator<AccountDto> _validator = validator ?? throw new ArgumentNullException(nameof(validator));

        //GetAll
        public async Task<IEnumerable<AccountDto>> GetAllAsync()
        {
            var accounts = await _accountRepository.GetAllAsync();
            return accounts.ToDtos();
        }

        //GetById
        public async Task<AccountDto?> GetByIdAsync(int id)
        {
            if (id <= 0)
            {
                throw new ArgumentException("Id must be greater than 0", nameof(id));
            }

            var account = await _accountRepository.GetByIdAsync(id);
            return account?.ToDto();
        }

        //GetPaged
        public async Task<PaginatedResult<AccountDto>> GetPagedAsync(QueryParameters parameters)
        {
            if (parameters == null)
            {
                throw new ArgumentNullException(nameof(parameters));
            }

            var result = await _accountRepository.GetPagedAsync(
                parameters.PageNumber,
                parameters.PageSize,
                parameters.SearchTerm,
                parameters.SortColumn,
                parameters.IsDescending);

            return new PaginatedResult<AccountDto>
            {
                Items = result.Items.ToDtos(),
                TotalCount = result.TotalCount,
                PageNumber = parameters.PageNumber,
                PageSize = parameters.PageSize
            };
        }

        //Create
        public async Task<AccountDto> CreateAsync(AccountDto accountDto)
        {
            if (accountDto == null)
            {
                throw new ArgumentNullException(nameof(accountDto));
            }

            var validationResult = await _validator.ValidateAsync(accountDto);
            if (!validationResult.IsValid)
            {
                throw new ValidationException(validationResult.Errors);
            }

            var account = accountDto.ToEntity();
            var createdAccount = await _accountRepository.AddAsync(account);
            return createdAccount.ToDto();
        }

        //Update
        public async Task<AccountDto> UpdateAsync(AccountDto accountDto)
        {
            if (accountDto == null)
            {
                throw new ArgumentNullException(nameof(accountDto));
            }

            if (accountDto.AccountId <= 0)
            {
                throw new ArgumentException("Account Id must be greater than 0", nameof(accountDto.AccountId));
            }

            var validationResult = await _validator.ValidateAsync(accountDto);
            if (!validationResult.IsValid)
            {
                throw new ValidationException(validationResult.Errors);
            }
            var existingAccount = await _accountRepository.GetByIdAsync(accountDto.AccountId);
            if (existingAccount == null)
            {
                throw new KeyNotFoundException($"Account with ID {accountDto.AccountId} not found");
            }

            accountDto.MapTo(existingAccount);
            var updatedAccount = await _accountRepository.UpdateAsync(existingAccount);
            return updatedAccount.ToDto();
        }

        //Delete
        public async Task DeleteAsync(int id)
        {
            if (id <= 0)
            {
                throw new ArgumentException("Id must be greater than 0", nameof(id));
            }

            var account = await _accountRepository.GetByIdAsync(id);
            if (account == null)
            {
                throw new KeyNotFoundException($"Account with ID {id} not found");
            }

            await _accountRepository.DeleteAsync(id);
        }
    }
}

