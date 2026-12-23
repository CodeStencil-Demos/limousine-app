using System.Security.Cryptography;
using System.Text;
using Microsoft.AspNetCore.Identity;

namespace API
{
    /// <summary>
    /// Settings the API needs before it can start.
    /// </summary>
    public static class ApiConfiguration
    {
        public const string AdminRole = "Admin";
        private const string LocalSettingsFile = "appsettings.Local.json";
        private const string DevelopmentKeyFile = "jwt-dev.key";
        private const int MinimumKeyLength = 64; // HMAC-SHA512 needs 512 bits

        /// <summary>
        /// Loads appsettings.Local.json, which holds this computer's connection string and is
        /// not committed. Environment variables and command-line arguments still override it.
        /// </summary>
        public static void AddLocalSettings(this WebApplicationBuilder builder, string[] args)
        {
            builder.Configuration.AddJsonFile(LocalSettingsFile, optional: true, reloadOnChange: false);
            builder.Configuration.AddEnvironmentVariables();
            builder.Configuration.AddCommandLine(args);
        }

        /// <summary>
        /// Checks the required settings and says how to fix what is missing.
        /// </summary>
        public static void EnsureRequiredSettings(this WebApplicationBuilder builder)
        {
            if (string.IsNullOrWhiteSpace(builder.Configuration.GetConnectionString("DefaultConnection")))
            {
                throw new InvalidOperationException(
                    $"No database connection is configured. Create {LocalSettingsFile} next to Program.cs containing " +
                    "{ \"ConnectionStrings\": { \"DefaultConnection\": \"<your connection string>\" } }, " +
                    "or set the environment variable ConnectionStrings__DefaultConnection.");
            }

            if (string.IsNullOrWhiteSpace(builder.Configuration["Jwt:Key"]) && builder.Environment.IsDevelopment())
            {
                builder.Configuration["Jwt:Key"] = GetDevelopmentKey(builder.Environment.ContentRootPath);
            }

            if (Encoding.UTF8.GetByteCount(builder.Configuration["Jwt:Key"] ?? string.Empty) < MinimumKeyLength)
            {
                throw new InvalidOperationException(
                    $"Jwt:Key must be a secret of at least {MinimumKeyLength} characters. " +
                    "Set the environment variable Jwt__Key. Do not commit the key.");
            }
        }

        /// <summary>
        /// Gives the account named in AdminUserName the Admin role when no account has it yet.
        /// </summary>
        public static async Task EnsureAdminRoleAsync(this WebApplication app)
        {
            var userName = app.Configuration["AdminUserName"];
            if (string.IsNullOrWhiteSpace(userName)) return;

            using var scope = app.Services.CreateScope();
            try
            {
                var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();
                var userManager = scope.ServiceProvider.GetRequiredService<UserManager<IdentityUser>>();

                if (!await roleManager.RoleExistsAsync(AdminRole))
                    await roleManager.CreateAsync(new IdentityRole(AdminRole));
                if ((await userManager.GetUsersInRoleAsync(AdminRole)).Count > 0) return;

                var admin = await userManager.FindByNameAsync(userName);
                if (admin == null)
                    app.Logger.LogWarning("There is no administrator: the account {UserName} does not exist.", userName);
                else
                    await userManager.AddToRoleAsync(admin, AdminRole);
            }
            catch (Exception ex)
            {
                // Let the API start, so the health checks and logs can show what is wrong
                app.Logger.LogError(ex, "Could not set up the administrator. Check the database connection and the AspNet tables.");
            }
        }

        // A random key per computer: signing in survives a restart and nothing secret is committed
        private static string GetDevelopmentKey(string folder)
        {
            var file = Path.Combine(folder, DevelopmentKeyFile);
            if (!File.Exists(file))
                File.WriteAllText(file, Convert.ToBase64String(RandomNumberGenerator.GetBytes(64)));
            return File.ReadAllText(file).Trim();
        }
    }
}

