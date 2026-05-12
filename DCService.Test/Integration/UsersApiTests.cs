using System.Net;
using System.Net.Http.Json;
using DCService.Test.Support;
using Xunit;

namespace DCService.Test.Integration;

public sealed class UsersApiTests : IClassFixture<ApiWebApplicationFactory>
{
    private readonly HttpClient _client;

    public UsersApiTests(ApiWebApplicationFactory factory)
    {
        _client = factory.CreateClient();
    }

    [Fact]
    public async Task GetUser_UnknownId_ReturnsNotFound()
    {
        var response = await _client.GetAsync($"/api/users/{Guid.NewGuid()}");
        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task CreateThenGetThenDelete_WorksEndToEnd()
    {
        var email = $"e2e_{Guid.NewGuid():N}@test.local";
        var createBody = new
        {
            userName = "E2E",
            userSurname = "User",
            userEmail = email,
            userPassword = "Aa1!aaaa"
        };

        var createResponse = await _client.PostAsJsonAsync("/api/users", createBody);
        Assert.Equal(HttpStatusCode.Created, createResponse.StatusCode);
        var id = await createResponse.Content.ReadFromJsonAsync<Guid>();
        Assert.NotEqual(Guid.Empty, id);

        var getResponse = await _client.GetAsync($"/api/users/{id}");
        Assert.Equal(HttpStatusCode.OK, getResponse.StatusCode);
        var dto = await getResponse.Content.ReadFromJsonAsync<UserResponse>();
        Assert.NotNull(dto);
        Assert.Equal(email, dto.email);

        var deleteResponse = await _client.DeleteAsync($"/api/users/{id}");
        Assert.Equal(HttpStatusCode.NoContent, deleteResponse.StatusCode);

        var getAgain = await _client.GetAsync($"/api/users/{id}");
        Assert.Equal(HttpStatusCode.NotFound, getAgain.StatusCode);
    }

    private sealed record UserResponse(Guid id, string firstName, string lastName, string email);
}
