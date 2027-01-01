using System.Net;
using System.Net.Http.Json;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;

namespace DotnetRestApiReference.Tests;

public class BirdTests : IDisposable
{
    private readonly string _databasePath = Path.Combine(Path.GetTempPath(), $"birds-test-{Guid.NewGuid()}.db");
    private readonly WebApplicationFactory<Program> _app;
    private readonly HttpClient _client;

    // xUnit runs this constructor before each test, so every test gets its own
    // copy of the app with a new, empty database.
    public BirdTests()
    {
        // Any environment other than Development leaves out the startup data.
        _app = new WebApplicationFactory<Program>()
            .WithWebHostBuilder(builder => builder
                .UseEnvironment("Testing")
                // Without pooling, the file is closed in time for Dispose to delete it.
                .UseSetting("ConnectionStrings:DefaultConnection", $"Data Source={_databasePath};Pooling=False"));
        _client = _app.CreateClient();
    }

    public void Dispose()
    {
        _app.Dispose();
        File.Delete(_databasePath);
    }

    // The parts of each response that the tests use
    private record RegionResponse(long Id);
    private record BirdResponse(string ImageUrl);

    // HttpClient only has async methods, so the tests use async and await.
    // A later lesson explains them.
    private async Task<long> CreateRegion()
    {
        var response = await _client.PostAsJsonAsync("/regions", new { name = "Eastern United States" });
        response.EnsureSuccessStatusCode();

        var region = await response.Content.ReadFromJsonAsync<RegionResponse>();
        return region!.Id;
    }

    // This posts the same JSON that a calling client would use in the live application
    private Task<HttpResponseMessage> PostCardinal(long regionId) =>
        _client.PostAsJsonAsync("/birds", new
        {
            commonName = "Northern Cardinal",
            species = "Cardinalis cardinalis",
            regionIds = new[] { regionId },
            imageUrl = "northern-cardinal.jpg"
        });

    [Fact]
    public async Task created_bird_has_an_image_that_can_be_fetched()
    {
        // Arrange
        var regionId = await CreateRegion();

        // Act
        var birdResponse = await PostCardinal(regionId);
        var bird = await birdResponse.Content.ReadFromJsonAsync<BirdResponse>();
        var imageResponse = await _client.GetAsync(bird!.ImageUrl);

        // Assert
        Assert.Equal(HttpStatusCode.Created, birdResponse.StatusCode);
        Assert.Equal(HttpStatusCode.OK, imageResponse.StatusCode);
        Assert.Equal("image/jpeg", imageResponse.Content.Headers.ContentType?.MediaType);
    }

    [Fact]
    public async Task creating_a_duplicate_bird_is_rejected()
    {
        // Arrange
        var regionId = await CreateRegion();
        var first = await PostCardinal(regionId);

        // Act
        var second = await PostCardinal(regionId);

        // Assert
        Assert.Equal(HttpStatusCode.Created, first.StatusCode);
        Assert.Equal(HttpStatusCode.Conflict, second.StatusCode);
    }

    [Fact]
    public async Task creating_a_bird_in_a_nonexistent_region_is_rejected()
    {
        // Act
        var response = await PostCardinal(regionId: 99);

        // Assert
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }
}
