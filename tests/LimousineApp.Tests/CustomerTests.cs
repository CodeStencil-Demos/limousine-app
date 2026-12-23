using System.Net;
using System.Net.Http.Json;
using Application.Common.Models;
using Application.DTOs;

namespace LimousineApp.Tests;

public class CustomerTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    [Fact]
    public async Task Customer_can_be_created_changed_and_deleted()
    {
        var client = await factory.CreateSignedInClientAsync("editor");

        var created = await CreateAsync(client, "Ada Lovelace", "London");
        created.City = "Paris";
        (await client.PutAsJsonAsync($"api/customers/{created.CustomerId}", created)).EnsureSuccessStatusCode();
        var changed = await client.GetFromJsonAsync<CustomerDto>($"api/customers/{created.CustomerId}");
        (await client.DeleteAsync($"api/customers/{created.CustomerId}")).EnsureSuccessStatusCode();
        var deleted = await client.GetAsync($"api/customers/{created.CustomerId}");

        Assert.Equal("Paris", changed!.City);
        Assert.Equal(HttpStatusCode.NotFound, deleted.StatusCode);
    }

    [Fact]
    public async Task Customer_needs_a_name()
    {
        var client = await factory.CreateSignedInClientAsync("noname");

        var response = await client.PostAsJsonAsync("api/customers", new CustomerDto { City = "London" });

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        Assert.Contains("Name is required.", await response.Content.ReadAsStringAsync());
    }

    [Fact]
    public async Task List_is_searched_sorted_and_split_into_pages()
    {
        var client = await factory.CreateSignedInClientAsync("reader");
        foreach (var name in new[] { "Berlin B", "Berlin C", "Berlin A" })
            await CreateAsync(client, name, "Berlin");
        await CreateAsync(client, "Someone else", "Rome");

        var page = await client.GetFromJsonAsync<PaginatedResult<CustomerDto>>(
            "api/customers/paged?pageNumber=1&pageSize=2&searchTerm=Berlin&sortColumn=Name");

        Assert.Equal(3, page!.TotalCount);
        Assert.Equal(["Berlin A", "Berlin B"], page.Items.Select(x => x.Name));
    }

    private static async Task<CustomerDto> CreateAsync(HttpClient client, string name, string city)
    {
        var response = await client.PostAsJsonAsync("api/customers", new CustomerDto { Name = name, City = city });
        response.EnsureSuccessStatusCode();
        return (await response.Content.ReadFromJsonAsync<CustomerDto>())!;
    }
}
