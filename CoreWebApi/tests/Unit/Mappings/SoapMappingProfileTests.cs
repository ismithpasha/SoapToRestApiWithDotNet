using AutoMapper;
using CoreWebApi.Infrastructure.Mappings;
using CoreWebApi.Infrastructure.Soap.Types;
using CoreWebApi.Domain.Entities;
using CoreWebApi.Tests.Unit;
using FluentAssertions;
using Microsoft.Extensions.DependencyInjection;

namespace CoreWebApi.Tests.Unit.Mappings;

public class SoapMappingProfileTests
{
    private readonly IMapper _mapper;

    public SoapMappingProfileTests()
    {
        _mapper = MapperFactory.Create(cfg => cfg.AddProfile<SoapMappingProfile>());
    }

    [Fact]
    public void Configuration_IsValid()
    {
        var mapper = MapperFactory.Create(cfg => cfg.AddProfile<SoapMappingProfile>());
        mapper.Should().NotBeNull();
    }

    [Fact]
    public void ArticleData_MapsTo_Article_WithAllFields()
    {
        var soap = new ArticleData
        {
            Id           = 7,
            Title        = "SOAP Title",
            Summary      = "SOAP Summary",
            Content      = "SOAP Content",
            AuthorId     = 2,
            AuthorName   = "Jane",
            CategoryId   = 3,
            CategoryName = "Tech",
            PublishedAt  = new DateTime(2024, 5, 1, 0, 0, 0, DateTimeKind.Utc),
            IsPublished  = true
        };

        var article = _mapper.Map<Article>(soap);

        article.Id.Should().Be(7);
        article.Title.Should().Be("SOAP Title");
        article.Summary.Should().Be("SOAP Summary");
        article.AuthorId.Should().Be(2);
        article.CategoryId.Should().Be(3);
        article.IsPublished.Should().BeTrue();
    }

    [Fact]
    public void ArticleData_NullStrings_MappedToEmpty()
    {
        var soap = new ArticleData { Id = 1, Title = null, AuthorName = null };
        var article = _mapper.Map<Article>(soap);

        article.Title.Should().Be(string.Empty);
        article.AuthorName.Should().Be(string.Empty);
    }

    [Fact]
    public void Article_MapsTo_CreateArticleRequest()
    {
        var article = new Article
        {
            Title       = "My Article",
            Summary     = "Brief",
            Content     = "Body",
            AuthorId    = 3,
            CategoryId  = 1,
            IsPublished = true
        };

        var request = _mapper.Map<CreateArticleRequest>(article);

        request.Title.Should().Be("My Article");
        request.AuthorId.Should().Be(3);
        request.CategoryId.Should().Be(1);
        request.IsPublished.Should().BeTrue();
    }

    [Fact]
    public void Article_MapsTo_UpdateArticleRequest()
    {
        var article = new Article { Id = 5, Title = "Updated", CategoryId = 2, IsPublished = false };
        var request = _mapper.Map<UpdateArticleRequest>(article);

        request.Id.Should().Be(5);
        request.Title.Should().Be("Updated");
        request.CategoryId.Should().Be(2);
        request.IsPublished.Should().BeFalse();
    }

    [Fact]
    public void AuthorData_MapsTo_Author_WithAllFields()
    {
        var soap = new AuthorData
        {
            Id        = 10,
            FirstName = "Alice",
            LastName  = "Wonder",
            Email     = "alice@example.com",
            Bio       = "Writes stuff",
            JoinedAt  = new DateTime(2022, 1, 1, 0, 0, 0, DateTimeKind.Utc)
        };

        var author = _mapper.Map<Author>(soap);

        author.Id.Should().Be(10);
        author.FirstName.Should().Be("Alice");
        author.LastName.Should().Be("Wonder");
        author.Email.Should().Be("alice@example.com");
        author.JoinedAt.Should().Be(soap.JoinedAt);
    }

    [Fact]
    public void CategoryData_MapsTo_Category()
    {
        var soap = new CategoryData { Id = 3, Name = "Tech", Description = "Technology", Slug = "tech" };
        var category = _mapper.Map<Category>(soap);

        category.Id.Should().Be(3);
        category.Name.Should().Be("Tech");
        category.Slug.Should().Be("tech");
    }

    [Fact]
    public void CommentData_MapsTo_Comment_WithAllFields()
    {
        var soap = new CommentData
        {
            Id          = 50,
            ArticleId   = 10,
            AuthorName  = "Bob",
            AuthorEmail = "bob@example.com",
            Content     = "Nice article!",
            PostedAt    = new DateTime(2024, 2, 14, 0, 0, 0, DateTimeKind.Utc),
            IsApproved  = false
        };

        var comment = _mapper.Map<Comment>(soap);

        comment.Id.Should().Be(50);
        comment.ArticleId.Should().Be(10);
        comment.AuthorName.Should().Be("Bob");
        comment.Content.Should().Be("Nice article!");
        comment.IsApproved.Should().BeFalse();
    }
}
