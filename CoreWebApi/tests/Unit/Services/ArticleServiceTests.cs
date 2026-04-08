using AutoMapper;
using CoreWebApi.Application.DTOs.Articles;
using CoreWebApi.Application.Mappings;
using CoreWebApi.Application.Services;
using CoreWebApi.Domain.Entities;
using CoreWebApi.Domain.Exceptions;
using CoreWebApi.Domain.Interfaces;
using FluentAssertions;
using Moq;

namespace CoreWebApi.Tests.Unit.Services;

public class ArticleServiceTests
{
    private readonly Mock<IArticleRepository> _repoMock = new();
    private readonly IMapper _mapper;
    private readonly ArticleService _sut;

    public ArticleServiceTests()
    {
        _mapper = MapperFactory.Create(cfg => cfg.AddProfile<ApplicationMappingProfile>());
        _sut = new ArticleService(_repoMock.Object, _mapper);
    }

    [Fact]
    public async Task GetAllAsync_ReturnsMappedDtos()
    {
        var articles = new List<Article>
        {
            new() { Id = 1, Title = "A", AuthorName = "Author" },
            new() { Id = 2, Title = "B", AuthorName = "Author2" }
        };
        _repoMock.Setup(r => r.GetAllAsync()).ReturnsAsync(articles);

        var result = await _sut.GetAllAsync();

        result.Should().HaveCount(2);
        result.First().Title.Should().Be("A");
    }

    [Fact]
    public async Task GetByIdAsync_ReturnsDto_WhenFound()
    {
        var article = new Article { Id = 5, Title = "Found", AuthorName = "X" };
        _repoMock.Setup(r => r.GetByIdAsync(5)).ReturnsAsync(article);

        var result = await _sut.GetByIdAsync(5);

        result.Id.Should().Be(5);
        result.Title.Should().Be("Found");
    }

    [Fact]
    public async Task GetByIdAsync_ThrowsNotFoundException_WhenNotFound()
    {
        _repoMock.Setup(r => r.GetByIdAsync(99)).ReturnsAsync((Article?)null);

        Func<Task> act = () => _sut.GetByIdAsync(99);

        await act.Should().ThrowAsync<NotFoundException>()
            .WithMessage("*99*");
    }

    [Fact]
    public async Task CreateAsync_ReturnsCreatedDto()
    {
        var dto = new CreateArticleDto { Title = "New", Summary = "S", Content = "C", AuthorId = 1, CategoryId = 1 };
        var created = new Article { Id = 10, Title = "New", AuthorName = "X" };
        _repoMock.Setup(r => r.CreateAsync(It.IsAny<Article>())).ReturnsAsync(created);

        var result = await _sut.CreateAsync(dto);

        result.Id.Should().Be(10);
        result.Title.Should().Be("New");
    }

    [Fact]
    public async Task UpdateAsync_ReturnsUpdatedDto_WhenArticleExists()
    {
        var existing = new Article { Id = 3, Title = "Old", AuthorName = "X" };
        var updated  = new Article { Id = 3, Title = "Updated", AuthorName = "X" };
        var dto      = new UpdateArticleDto { Title = "Updated", Summary = "S", Content = "C", CategoryId = 1 };

        _repoMock.Setup(r => r.GetByIdAsync(3)).ReturnsAsync(existing);
        _repoMock.Setup(r => r.UpdateAsync(It.IsAny<Article>())).ReturnsAsync(updated);

        var result = await _sut.UpdateAsync(3, dto);

        result.Title.Should().Be("Updated");
    }

    [Fact]
    public async Task UpdateAsync_ThrowsNotFoundException_WhenArticleMissing()
    {
        _repoMock.Setup(r => r.GetByIdAsync(42)).ReturnsAsync((Article?)null);

        Func<Task> act = () => _sut.UpdateAsync(42, new UpdateArticleDto());

        await act.Should().ThrowAsync<NotFoundException>();
    }

    [Fact]
    public async Task DeleteAsync_Succeeds_WhenArticleExists()
    {
        _repoMock.Setup(r => r.DeleteAsync(1)).ReturnsAsync(true);

        Func<Task> act = () => _sut.DeleteAsync(1);

        await act.Should().NotThrowAsync();
        _repoMock.Verify(r => r.DeleteAsync(1), Times.Once);
    }

    [Fact]
    public async Task DeleteAsync_ThrowsNotFoundException_WhenNotFound()
    {
        _repoMock.Setup(r => r.DeleteAsync(9)).ReturnsAsync(false);

        Func<Task> act = () => _sut.DeleteAsync(9);

        await act.Should().ThrowAsync<NotFoundException>();
    }
}
