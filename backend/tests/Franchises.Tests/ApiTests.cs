using System.Net;
using System.Net.Http.Json;
using Franchises.Api;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Xunit;

public class ApiTests : IDisposable
{
    private readonly string _file = Path.Combine(Path.GetTempPath(), $"{Guid.NewGuid()}.db");
    private readonly WebApplicationFactory<Program> _factory;
    private readonly HttpClient _client;

    public ApiTests()
    {
        _factory = new WebApplicationFactory<Program>().WithWebHostBuilder(b =>
        {
            b.UseSetting("Database:Provider", "Sqlite");
            b.UseSetting("ConnectionStrings:Sqlite", $"Data Source={_file};Pooling=False");
        });
        _client = _factory.CreateClient();
    }

    [Theory]
    [InlineData(null)]
    [InlineData("   ")]
    public async Task Rejects_blank_franchise_name(string? name)
    {
        var res = await _client.PostAsJsonAsync("/api/franchises", new { name });
        Assert.Equal(HttpStatusCode.BadRequest, res.StatusCode);
    }

    [Fact]
    public async Task Returns_404_for_unknown_franchise()
    {
        var res = await _client.PostAsJsonAsync("/api/franchises/999/branches", new { name = "North" });
        Assert.Equal(HttpStatusCode.NotFound, res.StatusCode);
    }

    [Fact]
    public async Task Full_flow_updates_stock_and_rejects_negative()
    {
        var f = await Post<FranchiseDto>("/api/franchises", new { name = "Acme" });
        var b = await Post<BranchDto>($"/api/franchises/{f.Id}/branches", new { name = "North" });
        var p = await Post<ProductDto>($"/api/branches/{b.Id}/products", new { name = "Coffee", stock = 1 });

        var ok = await _client.PatchAsJsonAsync($"/api/products/{p.Id}/stock", new { stock = 7 });
        Assert.Equal(7, (await ok.Content.ReadFromJsonAsync<ProductDto>())!.Stock);

        var bad = await _client.PatchAsJsonAsync($"/api/products/{p.Id}/stock", new { stock = -1 });
        Assert.Equal(HttpStatusCode.BadRequest, bad.StatusCode);
    }

    private async Task<T> Post<T>(string url, object body)
    {
        var res = await _client.PostAsJsonAsync(url, body);
        res.EnsureSuccessStatusCode();
        return (await res.Content.ReadFromJsonAsync<T>())!;
    }

    public void Dispose()
    {
        _factory.Dispose();
        File.Delete(_file);
    }
}
