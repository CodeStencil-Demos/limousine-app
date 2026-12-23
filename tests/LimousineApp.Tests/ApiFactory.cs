using System.Net.Http.Headers;
using System.Net.Http.Json;
using API;
using Application.DTOs;
using Infrastructure.Data;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;

namespace LimousineApp.Tests;

/// <summary>
/// Runs the real API with an in-memory database, so the tests need no SQL Server.
/// Rules that only the database checks, such as foreign keys, are not covered.
/// </summary>
public class ApiFactory : WebApplicationFactory<ApiExceptionHandler>
{
    public const string Password = "Passw0rd!";
    private readonly string _databaseName = Guid.NewGuid().ToString();

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.UseEnvironment("Testing");
        builder.UseSetting("ConnectionStrings:DefaultConnection", "not used");
        builder.UseSetting("Jwt:Key", new string('k', 64));
        builder.ConfigureServices(services =>
        {
            services.RemoveAll<DbContextOptions<LimousineAppContext>>();
            services.RemoveAll<IDbContextOptionsConfiguration<LimousineAppContext>>();
            services.AddDbContext<LimousineAppContext>(options => options.UseInMemoryDatabase(_databaseName));
        });
    }

    /// <summary>Signs up a new user and returns a client that is signed in as that user.</summary>
    public async Task<HttpClient> CreateSignedInClientAsync(string userName)
    {
        var client = CreateClient();
        var signUp = await client.PostAsJsonAsync("api/users",
            new UserDto { Username = userName, Email = $"{userName}@example.com", Password = Password });
        signUp.EnsureSuccessStatusCode();

        var response = await client.PostAsJsonAsync("api/auth/login",
            new LoginDto { Username = userName, Password = Password });
        var login = await response.Content.ReadFromJsonAsync<AuthResponseDto>();
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", login!.Token);
        return client;
    }
}
