using AutoMapper;
using CoreWebApi.Application.DTOs.Articles;
using CoreWebApi.Application.Interfaces;
using CoreWebApi.Domain.Entities;
using CoreWebApi.Domain.Exceptions;
using CoreWebApi.Domain.Interfaces;

namespace CoreWebApi.Application.Services;

public class ArticleService : IArticleService
{
    private readonly IArticleRepository _repository;
    private readonly IMapper _mapper;

    public ArticleService(IArticleRepository repository, IMapper mapper)
    {
        _repository = repository;
        _mapper = mapper;
    }

    public async Task<IEnumerable<ArticleDto>> GetAllAsync()
    {
        var articles = await _repository.GetAllAsync();
        return _mapper.Map<IEnumerable<ArticleDto>>(articles);
    }

    public async Task<ArticleDto> GetByIdAsync(int id)
    {
        var article = await _repository.GetByIdAsync(id)
            ?? throw new NotFoundException(nameof(Article), id);
        return _mapper.Map<ArticleDto>(article);
    }

    public async Task<IEnumerable<ArticleDto>> GetByCategoryAsync(int categoryId)
    {
        var articles = await _repository.GetByCategoryAsync(categoryId);
        return _mapper.Map<IEnumerable<ArticleDto>>(articles);
    }

    public async Task<IEnumerable<ArticleDto>> GetByAuthorAsync(int authorId)
    {
        var articles = await _repository.GetByAuthorAsync(authorId);
        return _mapper.Map<IEnumerable<ArticleDto>>(articles);
    }

    public async Task<ArticleDto> CreateAsync(CreateArticleDto dto)
    {
        var article = _mapper.Map<Article>(dto);
        var created = await _repository.CreateAsync(article);
        return _mapper.Map<ArticleDto>(created);
    }

    public async Task<ArticleDto> UpdateAsync(int id, UpdateArticleDto dto)
    {
        _ = await _repository.GetByIdAsync(id)
            ?? throw new NotFoundException(nameof(Article), id);

        var article = _mapper.Map<Article>(dto);
        article.Id = id;
        var updated = await _repository.UpdateAsync(article);
        return _mapper.Map<ArticleDto>(updated);
    }

    public async Task DeleteAsync(int id)
    {
        var deleted = await _repository.DeleteAsync(id);
        if (!deleted)
            throw new NotFoundException(nameof(Article), id);
    }
}
