using AutoMapper;
using CoreWebApi.Application.DTOs.Comments;
using CoreWebApi.Application.Mappings;
using CoreWebApi.Application.Services;
using CoreWebApi.Domain.Entities;
using CoreWebApi.Domain.Exceptions;
using CoreWebApi.Domain.Interfaces;
using FluentAssertions;
using Moq;

namespace CoreWebApi.Tests.Unit.Services;

public class CommentServiceTests
{
    private readonly Mock<ICommentRepository> _repoMock = new();
    private readonly IMapper _mapper;
    private readonly CommentService _sut;

    public CommentServiceTests()
    {
        _mapper = MapperFactory.Create(cfg => cfg.AddProfile<ApplicationMappingProfile>());
        _sut = new CommentService(_repoMock.Object, _mapper);
    }

    [Fact]
    public async Task GetByArticleAsync_ReturnsMappedComments()
    {
        var comments = new List<Comment>
        {
            new() { Id = 1, ArticleId = 10, AuthorName = "Alice", Content = "Nice!" }
        };
        _repoMock.Setup(r => r.GetByArticleAsync(10)).ReturnsAsync(comments);

        var result = await _sut.GetByArticleAsync(10);

        result.Should().HaveCount(1);
        result.First().AuthorName.Should().Be("Alice");
    }

    [Fact]
    public async Task AddAsync_ReturnsCreatedComment()
    {
        var dto     = new AddCommentDto { ArticleId = 5, AuthorName = "Bob", AuthorEmail = "b@b.com", Content = "Hello" };
        var created = new Comment { Id = 99, ArticleId = 5, AuthorName = "Bob", Content = "Hello" };
        _repoMock.Setup(r => r.AddAsync(It.IsAny<Comment>())).ReturnsAsync(created);

        var result = await _sut.AddAsync(dto);

        result.Id.Should().Be(99);
        result.AuthorName.Should().Be("Bob");
    }

    [Fact]
    public async Task ApproveAsync_ThrowsNotFoundException_WhenCommentNotFound()
    {
        _repoMock.Setup(r => r.ApproveAsync(55)).ReturnsAsync(false);

        Func<Task> act = () => _sut.ApproveAsync(55);

        await act.Should().ThrowAsync<NotFoundException>().WithMessage("*55*");
    }

    [Fact]
    public async Task DeleteAsync_Succeeds_WhenFound()
    {
        _repoMock.Setup(r => r.DeleteAsync(3)).ReturnsAsync(true);

        Func<Task> act = () => _sut.DeleteAsync(3);

        await act.Should().NotThrowAsync();
    }
}
