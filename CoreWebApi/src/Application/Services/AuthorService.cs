using AutoMapper;
using CoreWebApi.Application.DTOs.Authors;
using CoreWebApi.Application.Interfaces;
using CoreWebApi.Domain.Entities;
using CoreWebApi.Domain.Exceptions;
using CoreWebApi.Domain.Interfaces;

namespace CoreWebApi.Application.Services;

public class AuthorService : IAuthorService
{
    private readonly IAuthorRepository _repository;
    private readonly IMapper _mapper;

    public AuthorService(IAuthorRepository repository, IMapper mapper)
    {
        _repository = repository;
        _mapper = mapper;
    }

    public async Task<IEnumerable<AuthorDto>> GetAllAsync()
    {
        var authors = await _repository.GetAllAsync();
        return _mapper.Map<IEnumerable<AuthorDto>>(authors);
    }

    public async Task<AuthorDto> GetByIdAsync(int id)
    {
        var author = await _repository.GetByIdAsync(id)
            ?? throw new NotFoundException(nameof(Author), id);
        return _mapper.Map<AuthorDto>(author);
    }

    public async Task<AuthorDto> CreateAsync(CreateAuthorDto dto)
    {
        var author = _mapper.Map<Author>(dto);
        var created = await _repository.CreateAsync(author);
        return _mapper.Map<AuthorDto>(created);
    }

    public async Task DeleteAsync(int id)
    {
        var deleted = await _repository.DeleteAsync(id);
        if (!deleted)
            throw new NotFoundException(nameof(Author), id);
    }
}
