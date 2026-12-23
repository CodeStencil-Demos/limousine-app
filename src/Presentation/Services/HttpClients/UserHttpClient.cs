namespace Presentation.Services.HttpClients
{
    public class UserHttpClient(HttpClient httpClient, ILocalStorageService localStorage)
        : BaseHttpClient(httpClient, localStorage, BaseUrl), IUserService
    {
        private const string BaseUrl = "api/users";

        public async Task<IEnumerable<UserDto>> GetAllAsync() =>
            await base.GetAllAsync<UserDto>();

        public async Task<PaginatedResult<UserDto>> GetPagedAsync(QueryParameters parameters) =>
            await base.GetPagedAsync<UserDto>(parameters);

        public async Task<UserDto?> GetByIdAsync(string id) =>
            await FindAsync($"{BaseUrl}/{Uri.EscapeDataString(id)}");

        public async Task<UserDto?> GetByUsernameAsync(string username) =>
            await FindAsync($"{BaseUrl}/username/{Uri.EscapeDataString(username)}");

        public async Task<UserDto> CreateAsync(UserDto userDto) =>
            await base.CreateAsync(userDto);

        public async Task<UserDto> UpdateAsync(UserDto userDto)
        {
            if (string.IsNullOrEmpty(userDto.Id))
                throw new ArgumentException("User ID cannot be empty", nameof(userDto));

            using var response = await SendAsync(HttpMethod.Put, $"{BaseUrl}/{Uri.EscapeDataString(userDto.Id)}", JsonContent.Create(userDto));
            return await response.Content.ReadFromJsonAsync<UserDto>()
                ?? throw new InvalidOperationException("The server returned no user.");
        }

        public async Task DeleteAsync(string id)
        {
            using var response = await SendAsync(HttpMethod.Delete, $"{BaseUrl}/{Uri.EscapeDataString(id)}");
        }

        private async Task<UserDto?> FindAsync(string url)
        {
            try
            {
                using var response = await SendAsync(HttpMethod.Get, url);
                return await response.Content.ReadFromJsonAsync<UserDto>();
            }
            catch (HttpRequestException ex) when (ex.StatusCode == System.Net.HttpStatusCode.NotFound)
            {
                return null;
            }
        }
    }
}

