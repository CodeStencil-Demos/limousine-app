namespace Core.Interfaces
{
    public interface IAuthRepository
    {
        Task<AuthResult> LoginAsync(string username, string password);
        Task LogoutAsync();
    }
}
