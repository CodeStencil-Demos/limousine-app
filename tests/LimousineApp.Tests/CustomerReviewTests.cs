using System.Net;
using System.Net.Http.Json;
using Application.DTOs;

namespace LimousineApp.Tests;

public class CustomerReviewTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    [Theory]
    [InlineData(0)]
    [InlineData(6)]
    public async Task Rating_outside_1_to_5_is_refused_with_a_clear_message(int rating)
    {
        var client = await factory.CreateSignedInClientAsync($"critic{rating}");

        var response = await client.PostAsJsonAsync("api/customerreviews", CreateReview(rating));

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        Assert.Contains("Rating must be between 1 and 5.", await response.Content.ReadAsStringAsync());
    }

    [Theory]
    [InlineData(null)]
    [InlineData(1)]
    [InlineData(5)]
    public async Task Rating_from_1_to_5_or_none_is_accepted(int? rating)
    {
        var client = await factory.CreateSignedInClientAsync($"fan{rating}x");

        var response = await client.PostAsJsonAsync("api/customerreviews", CreateReview(rating));

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
    }

    private static CustomerReviewDto CreateReview(int? rating) => new() { CustomerId = 1, BookingId = 1, Rating = rating };
}
