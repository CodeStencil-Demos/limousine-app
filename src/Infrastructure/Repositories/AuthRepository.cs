using Microsoft.AspNetCore.Identity;
using Infrastructure.Authentication;

namespace Infrastructure.Repositories
{
    public class AuthRepository(
        UserManager<IdentityUser> userManager,
        SignInManager<IdentityUser> signInManager,
        JwtTokenGenerator tokenGenerator)
        : IAuthRepository
    {
        public async Task<AuthResult> LoginAsync(string username, string password)
        {
            var user = await FindByNameOrEmailAsync(username);
            if (user == null)
            {
                return new AuthResult { Success = false, Message = "Invalid credentials" };
            }

            var result = await signInManager.CheckPasswordSignInAsync(user, password, lockoutOnFailure: true);
            if (result.IsLockedOut)
            {
                return new AuthResult { Success = false, Message = "Too many failed attempts. Please try again in a few minutes." };
            }
            if (!result.Succeeded)
            {
                return new AuthResult { Success = false, Message = "Invalid credentials" };
            }

            return new AuthResult
            {
                Success = true,
                Token = tokenGenerator.GenerateToken(user, await userManager.GetRolesAsync(user))
            };
        }

        // Usernames cannot contain an @ (see UserDtoValidator), so nobody can sign up under someone else's email address
        private async Task<IdentityUser?> FindByNameOrEmailAsync(string nameOrEmail)
        {
            nameOrEmail = nameOrEmail.Trim();
            var user = await userManager.FindByNameAsync(nameOrEmail);
            if (user != null || !nameOrEmail.Contains('@')) return user;

            // The database does not enforce unique email addresses: refuse one that belongs to several accounts
            var email = userManager.NormalizeEmail(nameOrEmail);
            var users = await userManager.Users.Where(u => u.NormalizedEmail == email).Take(2).ToListAsync();
            return users.Count == 1 ? users[0] : null;
        }

        public async Task LogoutAsync()
        {
            await signInManager.SignOutAsync();
        }
    }
}
