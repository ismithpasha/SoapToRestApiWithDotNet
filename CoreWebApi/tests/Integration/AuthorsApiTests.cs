using System.Net;
using System.Net.Http.Json;
using CoreWebApi.Application.DTOs.Authors;
using CoreWebApi.Tests.Integration.Infrastructure;
using FluentAssertions;

namespace CoreWebApi.Tests.Integration;

public class AuthorsApiTests : IClassFixture<BlogApiFactory>
{
    private readonly BlogApiFactory _factory;

    public AuthorsApiTests(BlogApiFactory factory) => _factory = factory;

    [Fact]
    public async Task GetAll_WithReadScope_Returns200AndAuthors()
    {
        var client = _factory.CreateClientWithScopes(BlogApiFactory.ReadScope);

        var response = await client.GetAsync("/api/authors");

        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var authors = await response.Content.ReadFromJsonAsync<List<AuthorDto>>();
        authors.Should().NotBeNull().And.HaveCountGreaterThan(0);
        authors!.First().Email.Should().NotBeEmpty();
    }

    [Fact]
    public async Task GetAll_WithoutAuth_Returns401()
    {
        var response = await _factory.CreateUnauthenticatedClient().GetAsync("/api/authors");
        response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task GetById_ExistingAuthor_Returns200WithCorrectShape()
    {
        var client = _factory.CreateClientWithScopes(BlogApiFactory.ReadScope);

        var response = await client.GetAsync("/api/authors/1");

        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var author = await response.Content.ReadFromJsonAsync<AuthorDto>();
        author.Should().NotBeNull();
        author!.Id.Should().Be(1);
        author.FirstName.Should().NotBeEmpty();
        author.Email.Should().NotBeEmpty();
    }

    [Fact]
    public async Task GetById_NonExistentAuthor_Returns404()
    {
        var client   = _factory.CreateClientWithScopes(BlogApiFactory.ReadScope);
        var response = await client.GetAsync("/api/authors/9999");
        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
    }

    [Fact]
    public async Task Create_WithWriteScope_Returns201()
    {
        var client  = _factory.CreateClientWithScopes(BlogApiFactory.WriteScope);
        var payload = new CreateAuthorDto
        {
            FirstName = "Alice",
            LastName  = "Smith",
            Email     = "alice@example.com",
            Bio       = "A writer"
        };

        var response = await client.PostAsJsonAsync("/api/authors", payload);

        response.StatusCode.Should().Be(HttpStatusCode.Created);
        var author = await response.Content.ReadFromJsonAsync<AuthorDto>();
        author!.FirstName.Should().Be("Alice");
    }

    [Fact]
    public async Task Create_InvalidEmail_Returns422()
    {
        var client   = _factory.CreateClientWithScopes(BlogApiFactory.WriteScope);
        var response = await client.PostAsJsonAsync("/api/authors",
            new CreateAuthorDto { FirstName = "X", LastName = "Y", Email = "not-an-email", Bio = "" });
        response.StatusCode.Should().Be(HttpStatusCode.UnprocessableEntity);
    }

    [Fact]
    public async Task Delete_WithDeleteScope_Returns204()
    {
        var client   = _factory.CreateClientWithScopes(BlogApiFactory.DeleteScope);
        var response = await client.DeleteAsync("/api/authors/1");
        response.StatusCode.Should().Be(HttpStatusCode.NoContent);
    }
}
