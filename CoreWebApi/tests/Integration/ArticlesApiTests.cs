using System.Net;
using System.Net.Http.Json;
using CoreWebApi.Application.DTOs.Articles;
using CoreWebApi.Tests.Integration.Infrastructure;
using FluentAssertions;

namespace CoreWebApi.Tests.Integration;

public class ArticlesApiTests : IClassFixture<BlogApiFactory>
{
    private readonly BlogApiFactory _factory;

    public ArticlesApiTests(BlogApiFactory factory) => _factory = factory;

    [Fact]
    public async Task GetAll_WithReadScope_Returns200AndArticles()
    {
        var client = _factory.CreateClientWithScopes(BlogApiFactory.ReadScope);

        var response = await client.GetAsync("/api/articles");

        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var articles = await response.Content.ReadFromJsonAsync<List<ArticleDto>>();
        articles.Should().NotBeNull();
        articles!.Should().HaveCountGreaterThan(0);
        articles.First().Title.Should().Be("Integration Test Article");
    }

    [Fact]
    public async Task GetAll_WithoutAuth_Returns401()
    {
        var client   = _factory.CreateUnauthenticatedClient();
        var response = await client.GetAsync("/api/articles");
        response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task GetAll_WithWrongScope_Returns403()
    {
        var client   = _factory.CreateClientWithScopes(BlogApiFactory.WriteScope);
        var response = await client.GetAsync("/api/articles");
        response.StatusCode.Should().Be(HttpStatusCode.Forbidden);
    }

    [Fact]
    public async Task GetById_ExistingId_Returns200WithCorrectShape()
    {
        var client = _factory.CreateClientWithScopes(BlogApiFactory.ReadScope);

        var response = await client.GetAsync("/api/articles/1");

        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var article = await response.Content.ReadFromJsonAsync<ArticleDto>();
        article.Should().NotBeNull();
        article!.Id.Should().Be(1);
        article.Title.Should().NotBeEmpty();
        article.AuthorId.Should().BeGreaterThan(0);
        article.CategoryId.Should().BeGreaterThan(0);
    }

    [Fact]
    public async Task GetById_NonExistentId_Returns404()
    {
        var client   = _factory.CreateClientWithScopes(BlogApiFactory.ReadScope);
        var response = await client.GetAsync("/api/articles/9999");
        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
    }

    [Fact]
    public async Task Create_WithWriteScope_Returns201AndCreatedArticle()
    {
        var client  = _factory.CreateClientWithScopes(BlogApiFactory.WriteScope);
        var payload = new CreateArticleDto
        {
            Title       = "New Article",
            Summary     = "A summary",
            Content     = "Full content here",
            AuthorId    = 1,
            CategoryId  = 1,
            IsPublished = true
        };

        var response = await client.PostAsJsonAsync("/api/articles", payload);

        response.StatusCode.Should().Be(HttpStatusCode.Created);
        var article = await response.Content.ReadFromJsonAsync<ArticleDto>();
        article.Should().NotBeNull();
        article!.Title.Should().Be("New Article");
    }

    [Fact]
    public async Task Create_WithReadScopeOnly_Returns403()
    {
        var client   = _factory.CreateClientWithScopes(BlogApiFactory.ReadScope);
        var response = await client.PostAsJsonAsync("/api/articles", new CreateArticleDto());
        response.StatusCode.Should().Be(HttpStatusCode.Forbidden);
    }

    [Fact]
    public async Task Create_InvalidPayload_Returns422()
    {
        var client   = _factory.CreateClientWithScopes(BlogApiFactory.WriteScope);
        var response = await client.PostAsJsonAsync("/api/articles",
            new CreateArticleDto { Title = "", Summary = "", Content = "", AuthorId = 0, CategoryId = 0 });
        response.StatusCode.Should().Be(HttpStatusCode.UnprocessableEntity);
    }

    [Fact]
    public async Task Delete_WithDeleteScope_Returns204()
    {
        var client   = _factory.CreateClientWithScopes(BlogApiFactory.DeleteScope);
        var response = await client.DeleteAsync("/api/articles/1");
        response.StatusCode.Should().Be(HttpStatusCode.NoContent);
    }

    [Fact]
    public async Task Delete_WithoutDeleteScope_Returns403()
    {
        var client   = _factory.CreateClientWithScopes(BlogApiFactory.ReadScope);
        var response = await client.DeleteAsync("/api/articles/1");
        response.StatusCode.Should().Be(HttpStatusCode.Forbidden);
    }

    [Fact]
    public async Task GetByCategory_WithReadScope_Returns200()
    {
        var client   = _factory.CreateClientWithScopes(BlogApiFactory.ReadScope);
        var response = await client.GetAsync("/api/articles/by-category/1");
        response.StatusCode.Should().Be(HttpStatusCode.OK);
    }
}
