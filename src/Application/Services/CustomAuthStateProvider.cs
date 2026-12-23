namespace Application.Services
{
    public class CustomAuthStateProvider(ILocalStorageService localStorage) : AuthenticationStateProvider
    {
        private readonly AuthenticationState _anonymous = new(new ClaimsPrincipal(new ClaimsIdentity()));

        public override async Task<AuthenticationState> GetAuthenticationStateAsync()
        {
            try
            {
                var token = await localStorage.GetItemAsync<string>("authToken");

                return IsTokenValid(token)
                    ? new AuthenticationState(CreateUser(token!))
                    : _anonymous;
            }
            catch
            {
                return _anonymous;
            }
        }

        public async Task MarkUserAsAuthenticated(string token)
        {
            await localStorage.SetItemAsync("authToken", token);

            var authState = Task.FromResult(new AuthenticationState(CreateUser(token)));
            NotifyAuthenticationStateChanged(authState);
        }

        public async Task MarkUserAsLoggedOut()
        {
            await localStorage.RemoveItemAsync("authToken");
            var authState = Task.FromResult(_anonymous);
            NotifyAuthenticationStateChanged(authState);
        }

        /// <summary>
        /// Whether the token can be read and has not expired. The API does the real check.
        /// </summary>
        public static bool IsTokenValid(string? token)
        {
            var handler = new JwtSecurityTokenHandler();
            return !string.IsNullOrWhiteSpace(token)
                && handler.CanReadToken(token)
                && handler.ReadJwtToken(token).ValidTo > DateTime.UtcNow;
        }

        // The token uses the short claim names "unique_name" and "role"
        private static ClaimsPrincipal CreateUser(string token) =>
            new(new ClaimsIdentity(new JwtSecurityTokenHandler().ReadJwtToken(token).Claims, "jwt", "unique_name", "role"));
    }
}
