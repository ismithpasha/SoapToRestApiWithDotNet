using System.Net;
using System.Net.Http.Json;
using CoreWebApi.Application.DTOs.Comments;
using CoreWebApi.Tests.Integration.Infrastructure;
using FluentAssertions;

namespace CoreWebApi.Tests.Integration;

public class CommentsApiTests : IClassFixture<BlogApiFactory>
{
    private readonly BlogApiFactory _factory;

    public CommentsApiTests(BlogApiFactory factory) => _factory = factory;

    [Fact]
    public async Task GetByArticle_WithReadScope_Returns200AndComments()
    {
        var client = _factory.CreateClientWithScopes(BlogApiFactory.ReadScope);

        var response = await client.GetAsync("/api/articles/1/comments");

        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var comments = await response.Content.ReadFromJsonAsync<List<CommentDto>>();
        comments.Should().NotBeNull().And.HaveCountGreaterThan(0);
        comments!.First().ArticleId.Should().Be(1);
        comments.First().AuthorName.Should().NotBeEmpty();
    }

    [Fact]
    public async Task GetByArticle_WithoutAuth_Returns401()
    {
        var response = await _factory.CreateUnauthenticatedClient().GetAsync("/api/articles/1/comments");
        response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task AddComment_WithWriteScope_Returns201()
    {
        var client  = _factory.CreateClientWithScopes(BlogApiFactory.WriteScope);
        var payload = new AddCommentDto
        {
            ArticleId   = 1,
            AuthorName  = "Test Commenter",
            AuthorEmail = "tc@example.com",
            Content     = "This is a great article!"
        };

        var response = await client.PostAsJsonAsync("/api/articles/1/comments", payload);

        response.StatusCode.Should().Be(HttpStatusCode.Created);
        var comment = await response.Content.ReadFromJsonAsync<CommentDto>();
        comment.Should().NotBeNull();
        comment!.ArticleId.Should().Be(1);
        comment.AuthorName.Should().Be("Test Commenter");
        comment.IsApproved.Should().BeFalse();
    }

    [Fact]
    public async Task AddComment_InvalidEmail_Returns422()
    {
        var client   = _factory.CreateClientWithScopes(BlogApiFactory.WriteScope);
        var response = await client.PostAsJsonAsync("/api/articles/1/comments",
            new AddCommentDto { ArticleId = 1, AuthorName = "X", AuthorEmail = "bad-email", Content = "Hi" });
        response.StatusCode.Should().Be(HttpStatusCode.UnprocessableEntity);
    }

    [Fact]
    public async Task AddComment_WithReadScopeOnly_Returns403()
    {
        var client   = _factory.CreateClientWithScopes(BlogApiFactory.ReadScope);
        var response = await client.PostAsJsonAsync("/api/articles/1/comments", new AddCommentDto());
        response.StatusCode.Should().Be(HttpStatusCode.Forbidden);
    }

    [Fact]
    public async Task ApproveComment_WithModerateScope_Returns204()
    {
        var client   = _factory.CreateClientWithScopes(BlogApiFactory.ModerateScope);
        var response = await client.PatchAsync("/api/articles/1/comments/1/approve", null);
        response.StatusCode.Should().Be(HttpStatusCode.NoContent);
    }

    [Fact]
    public async Task ApproveComment_WithoutModerateScope_Returns403()
    {
        var client   = _factory.CreateClientWithScopes(BlogApiFactory.WriteScope);
        var response = await client.PatchAsync("/api/articles/1/comments/1/approve", null);
        response.StatusCode.Should().Be(HttpStatusCode.Forbidden);
    }

    [Fact]
    public async Task DeleteComment_WithDeleteScope_Returns204()
    {
        var client   = _factory.CreateClientWithScopes(BlogApiFactory.DeleteScope);
        var response = await client.DeleteAsync("/api/articles/1/comments/1");
        response.StatusCode.Should().Be(HttpStatusCode.NoContent);
    }

    [Fact]
    public async Task DeleteComment_WithoutDeleteScope_Returns403()
    {
        var client   = _factory.CreateClientWithScopes(BlogApiFactory.ReadScope);
        var response = await client.DeleteAsync("/api/articles/1/comments/1");
        response.StatusCode.Should().Be(HttpStatusCode.Forbidden);
    }
}
