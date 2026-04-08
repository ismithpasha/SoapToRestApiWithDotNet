using AutoMapper;
using CoreWebApi.Application.DTOs.Authors;
using CoreWebApi.Application.Mappings;
using CoreWebApi.Application.Services;
using CoreWebApi.Domain.Entities;
using CoreWebApi.Domain.Exceptions;
using CoreWebApi.Domain.Interfaces;
using FluentAssertions;
using Moq;

namespace CoreWebApi.Tests.Unit.Services;

public class AuthorServiceTests
{
    private readonly Mock<IAuthorRepository> _repoMock = new();
    private readonly IMapper _mapper;
    private readonly AuthorService _sut;

    public AuthorServiceTests()
    {
        _mapper = MapperFactory.Create(cfg => cfg.AddProfile<ApplicationMappingProfile>());
        _sut = new AuthorService(_repoMock.Object, _mapper);
    }

    [Fact]
    public async Task GetAllAsync_ReturnsMappedDtos()
    {
        var authors = new List<Author>
        {
            new() { Id = 1, FirstName = "Jane", LastName = "Doe", Email = "j@d.com" }
        };
        _repoMock.Setup(r => r.GetAllAsync()).ReturnsAsync(authors);

        var result = await _sut.GetAllAsync();

        result.Should().HaveCount(1);
        result.First().FirstName.Should().Be("Jane");
    }

    [Fact]
    public async Task GetByIdAsync_ThrowsNotFoundException_WhenMissing()
    {
        _repoMock.Setup(r => r.GetByIdAsync(7)).ReturnsAsync((Author?)null);

        Func<Task> act = () => _sut.GetByIdAsync(7);

        await act.Should().ThrowAsync<NotFoundException>().WithMessage("*7*");
    }

    [Fact]
    public async Task CreateAsync_ReturnsCreatedAuthor()
    {
        var dto     = new CreateAuthorDto { FirstName = "Bob", LastName = "B", Email = "b@b.com", Bio = "" };
        var created = new Author { Id = 5, FirstName = "Bob", LastName = "B", Email = "b@b.com" };
        _repoMock.Setup(r => r.CreateAsync(It.IsAny<Author>())).ReturnsAsync(created);

        var result = await _sut.CreateAsync(dto);

        result.Id.Should().Be(5);
        result.FirstName.Should().Be("Bob");
    }

    [Fact]
    public async Task DeleteAsync_ThrowsNotFoundException_WhenNotFound()
    {
        _repoMock.Setup(r => r.DeleteAsync(20)).ReturnsAsync(false);

        Func<Task> act = () => _sut.DeleteAsync(20);

        await act.Should().ThrowAsync<NotFoundException>();
    }
}
