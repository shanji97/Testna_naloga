using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using PoC.Core.Contracts;
using PoC.Core.Model;

namespace PoC.Tests.Endpoints;

public sealed class ApiContractTests
{
    [Fact]
    public async Task DefaultRepository_FilterUpdateAndReadBack_PreservesContract()
    {
        var cancellationToken = TestContext.Current.CancellationToken;
        await using var factory = new WebApplicationFactory<Program>();
        using var client = factory.CreateClient(new() { BaseAddress = new Uri("https://localhost") });

        var products = await client.GetFromJsonAsync<List<Product>>(
            "/api/products?name=lap", cancellationToken);
        var laptop = Assert.Single(Assert.IsType<List<Product>>(products));
        Assert.Equal(1, laptop.Id);
        Assert.Equal("Laptop", laptop.Name);

        using var update = await client.PatchAsJsonAsync(
            "/api/products/1", new UpdateProductRequest("Updated Laptop", 999.99m), cancellationToken);
        Assert.Equal(HttpStatusCode.OK, update.StatusCode);

        var updated = await client.GetFromJsonAsync<List<Product>>(
            "/api/products?name=Updated%20Laptop", cancellationToken);
        var updatedLaptop = Assert.Single(Assert.IsType<List<Product>>(updated));
        Assert.Equal(999.99m, updatedLaptop.Price);
        Assert.Equal(1, updatedLaptop.CategoryId);
    }

    [Fact]
    public async Task SwaggerDocument_ContainsBothPublicProductRoutes()
    {
        var cancellationToken = TestContext.Current.CancellationToken;
        await using var factory = new WebApplicationFactory<Program>();
        await using var developmentFactory = factory.WithWebHostBuilder(
            builder => builder.UseEnvironment("Development"));
        using var client = developmentFactory.CreateClient(new() { BaseAddress = new Uri("https://localhost") });
        using var response = await client.GetAsync("/swagger/v1/swagger.json", cancellationToken);
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        using var document = JsonDocument.Parse(await response.Content.ReadAsStringAsync(cancellationToken));
        var paths = document.RootElement.GetProperty("paths");
        Assert.True(paths.GetProperty("/api/products").TryGetProperty("get", out _));
        Assert.True(paths.GetProperty("/api/products/{id}").TryGetProperty("patch", out _));
    }
}
