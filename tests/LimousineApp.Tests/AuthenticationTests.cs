using System.Net;
using System.Net.Http.Json;
using Application.DTOs;

namespace LimousineApp.Tests;

public class AuthenticationTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    [Theory]
    [InlineData("api/customers")]
    [InlineData("api/bookings/paged")]
    [InlineData("api/users")]
    public async Task Data_needs_a_login(string url)
    {
        var response = await factory.CreateClient().GetAsync(url);

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task Wrong_password_is_refused()
    {
        await factory.CreateSignedInClientAsync("wrongpassword");

        var response = await factory.CreateClient().PostAsJsonAsync("api/auth/login",
            new LoginDto { Username = "wrongpassword", Password = "Another1!" });

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Theory]
    [InlineData("admin", ApiFactory.Password)]
    [InlineData("weakpassword", "abc")]
    [InlineData("nopassword", null)]
    public async Task Bad_sign_up_is_refused(string userName, string? password)
    {
        var response = await factory.CreateClient().PostAsJsonAsync("api/users",
            new UserDto { Username = userName, Email = $"{userName}@example.com", Password = password });

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task Ordinary_user_cannot_list_the_users()
    {
        var client = await factory.CreateSignedInClientAsync("ordinary");

        var response = await client.GetAsync("api/users");

        Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
    }
}
