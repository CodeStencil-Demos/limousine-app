namespace Presentation.Services.HttpClients
{
    public class AuthHttpClient(HttpClient httpClient, ILocalStorageService localStorageService)
        : IAuthService
    {
        public const string TokenKey = "authToken";
        private const string BaseUrl = "api/auth";

        public async Task<AuthResponseDto> LoginAsync(LoginDto loginDto)
        {
            try
            {
                var response = await httpClient.PostAsJsonAsync($"{BaseUrl}/login", loginDto);
                if (response.StatusCode != System.Net.HttpStatusCode.Unauthorized)
                    await response.EnsureSuccessAsync();

                // A refused login also carries a message for the user
                var authResponse = await response.Content.ReadFromJsonAsync<AuthResponseDto>() ?? new AuthResponseDto();
                if (authResponse.IsAuthenticated)
                    await localStorageService.SetItemAsync(TokenKey, authResponse.Token);
                return authResponse;
            }
            catch (HttpRequestException ex)
            {
                return new AuthResponseDto
                {
                    IsAuthenticated = false,
                    Message = $"Login failed: {ex.Message}"
                };
            }
            catch (JsonException ex)
            {
                return new AuthResponseDto
                {
                    IsAuthenticated = false,
                    Message = $"Error processing response: {ex.Message}"
                };
            }
        }

        public async Task LogoutAsync()
        {
            try
            {
                await localStorageService.RemoveItemAsync(TokenKey);
                await httpClient.PostAsync($"{BaseUrl}/logout", null);
            }
            catch (HttpRequestException)
            {
                // The token is already gone, so the user is signed out even when the API cannot be reached
            }
        }
    }
}
