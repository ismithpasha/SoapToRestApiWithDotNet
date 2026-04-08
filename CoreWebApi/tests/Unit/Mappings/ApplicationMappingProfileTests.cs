using AutoMapper;
using CoreWebApi.Application.Mappings;
using CoreWebApi.Domain.Entities;
using CoreWebApi.Application.DTOs.Articles;
using CoreWebApi.Application.DTOs.Authors;
using CoreWebApi.Application.DTOs.Categories;
using CoreWebApi.Application.DTOs.Comments;
using FluentAssertions;

namespace CoreWebApi.Tests.Unit.Mappings;

public class ApplicationMappingProfileTests
{
    private readonly IMapper _mapper;

    public ApplicationMappingProfileTests()
    {
        _mapper = MapperFactory.Create(cfg => cfg.AddProfile<ApplicationMappingProfile>());
    }

    [Fact]
    public void Configuration_IsValid()
    {
        var mapper = MapperFactory.Create(cfg => cfg.AddProfile<ApplicationMappingProfile>());
        mapper.Should().NotBeNull();
    }

    [Fact]
    public void Article_MapsTo_ArticleDto_WithAllFields()
    {
        var article = new Article
        {
            Id           = 1,
            Title        = "Test Title",
            Summary      = "Test Summary",
            Content      = "Test Content",
            AuthorId     = 5,
            AuthorName   = "John Doe",
            CategoryId   = 3,
            CategoryName = "Tech",
            PublishedAt  = new DateTime(2024, 1, 15, 0, 0, 0, DateTimeKind.Utc),
            IsPublished  = true
        };

        var dto = _mapper.Map<ArticleDto>(article);

        dto.Id.Should().Be(article.Id);
        dto.Title.Should().Be(article.Title);
        dto.Summary.Should().Be(article.Summary);
        dto.Content.Should().Be(article.Content);
        dto.AuthorId.Should().Be(article.AuthorId);
        dto.AuthorName.Should().Be(article.AuthorName);
        dto.CategoryId.Should().Be(article.CategoryId);
        dto.CategoryName.Should().Be(article.CategoryName);
        dto.PublishedAt.Should().Be(article.PublishedAt);
        dto.IsPublished.Should().BeTrue();
    }

    [Fact]
    public void CreateArticleDto_MapsTo_Article()
    {
        var dto = new CreateArticleDto
        {
            Title       = "New Article",
            Summary     = "Summary",
            Content     = "Content body",
            AuthorId    = 2,
            CategoryId  = 4,
            IsPublished = false
        };

        var article = _mapper.Map<Article>(dto);

        article.Title.Should().Be(dto.Title);
        article.AuthorId.Should().Be(dto.AuthorId);
        article.CategoryId.Should().Be(dto.CategoryId);
        article.IsPublished.Should().BeFalse();
    }

    [Fact]
    public void UpdateArticleDto_MapsTo_Article()
    {
        var dto = new UpdateArticleDto
        {
            Title       = "Updated",
            Summary     = "Updated summary",
            Content     = "Updated content",
            CategoryId  = 7,
            IsPublished = true
        };

        var article = _mapper.Map<Article>(dto);

        article.Title.Should().Be(dto.Title);
        article.CategoryId.Should().Be(dto.CategoryId);
        article.IsPublished.Should().BeTrue();
    }

    [Fact]
    public void Author_MapsTo_AuthorDto_WithAllFields()
    {
        var author = new Author
        {
            Id        = 10,
            FirstName = "Jane",
            LastName  = "Smith",
            Email     = "jane@example.com",
            Bio       = "A writer",
            JoinedAt  = new DateTime(2023, 6, 1, 0, 0, 0, DateTimeKind.Utc)
        };

        var dto = _mapper.Map<AuthorDto>(author);

        dto.Id.Should().Be(author.Id);
        dto.FirstName.Should().Be(author.FirstName);
        dto.LastName.Should().Be(author.LastName);
        dto.Email.Should().Be(author.Email);
        dto.Bio.Should().Be(author.Bio);
        dto.JoinedAt.Should().Be(author.JoinedAt);
    }

    [Fact]
    public void Category_MapsTo_CategoryDto()
    {
        var category = new Category { Id = 2, Name = "Tech", Description = "Technology", Slug = "tech" };
        var dto = _mapper.Map<CategoryDto>(category);

        dto.Id.Should().Be(2);
        dto.Name.Should().Be("Tech");
        dto.Slug.Should().Be("tech");
    }

    [Fact]
    public void Comment_MapsTo_CommentDto_WithAllFields()
    {
        var comment = new Comment
        {
            Id          = 99,
            ArticleId   = 5,
            AuthorName  = "Reader",
            AuthorEmail = "reader@example.com",
            Content     = "Great post!",
            PostedAt    = new DateTime(2024, 3, 10, 0, 0, 0, DateTimeKind.Utc),
            IsApproved  = true
        };

        var dto = _mapper.Map<CommentDto>(comment);

        dto.Id.Should().Be(comment.Id);
        dto.ArticleId.Should().Be(comment.ArticleId);
        dto.AuthorName.Should().Be(comment.AuthorName);
        dto.AuthorEmail.Should().Be(comment.AuthorEmail);
        dto.Content.Should().Be(comment.Content);
        dto.IsApproved.Should().BeTrue();
    }
}
