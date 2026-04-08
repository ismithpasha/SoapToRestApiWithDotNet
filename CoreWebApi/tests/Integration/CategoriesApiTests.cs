using System.Net;
using System.Net.Http.Json;
using CoreWebApi.Application.DTOs.Categories;
using CoreWebApi.Tests.Integration.Infrastructure;
using FluentAssertions;

namespace CoreWebApi.Tests.Integration;

public class CategoriesApiTests : IClassFixture<BlogApiFactory>
{
    private readonly BlogApiFactory _factory;

    public CategoriesApiTests(BlogApiFactory factory) => _factory = factory;

    [Fact]
    public async Task GetAll_WithReadScope_Returns200AndCategories()
    {
        var client = _factory.CreateClientWithScopes(BlogApiFactory.ReadScope);

        var response = await client.GetAsync("/api/categories");

        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var categories = await response.Content.ReadFromJsonAsync<List<CategoryDto>>();
        categories.Should().NotBeNull().And.HaveCountGreaterThan(0);
        categories!.First().Name.Should().NotBeEmpty();
        categories.First().Slug.Should().NotBeEmpty();
    }

    [Fact]
    public async Task GetById_ExistingCategory_Returns200WithShape()
    {
        var client = _factory.CreateClientWithScopes(BlogApiFactory.ReadScope);

        var response = await client.GetAsync("/api/categories/1");

        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var category = await response.Content.ReadFromJsonAsync<CategoryDto>();
        category.Should().NotBeNull();
        category!.Id.Should().Be(1);
        category.Slug.Should().NotBeEmpty();
    }

    [Fact]
    public async Task GetById_NonExistent_Returns404()
    {
        var client   = _factory.CreateClientWithScopes(BlogApiFactory.ReadScope);
        var response = await client.GetAsync("/api/categories/9999");
        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
    }

    [Fact]
    public async Task Create_WithWriteScope_Returns201()
    {
        var client  = _factory.CreateClientWithScopes(BlogApiFactory.WriteScope);
        var payload = new CreateCategoryDto { Name = "Science", Description = "Science articles", Slug = "science" };

        var response = await client.PostAsJsonAsync("/api/categories", payload);

        response.StatusCode.Should().Be(HttpStatusCode.Created);
        var category = await response.Content.ReadFromJsonAsync<CategoryDto>();
        category!.Name.Should().Be("Science");
    }

    [Fact]
    public async Task Create_InvalidSlug_Returns422()
    {
        var client   = _factory.CreateClientWithScopes(BlogApiFactory.WriteScope);
        var response = await client.PostAsJsonAsync("/api/categories",
            new CreateCategoryDto { Name = "X", Description = "", Slug = "Has Spaces!" });
        response.StatusCode.Should().Be(HttpStatusCode.UnprocessableEntity);
    }

    [Fact]
    public async Task GetAll_WithoutAuth_Returns401()
    {
        var response = await _factory.CreateUnauthenticatedClient().GetAsync("/api/categories");
        response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }
}
