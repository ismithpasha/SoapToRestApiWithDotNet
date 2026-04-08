using CoreWebApi.Application.DTOs.Articles;

namespace CoreWebApi.Application.Interfaces;

public interface IArticleService
{
    Task<IEnumerable<ArticleDto>> GetAllAsync();
    Task<ArticleDto> GetByIdAsync(int id);
    Task<IEnumerable<ArticleDto>> GetByCategoryAsync(int categoryId);
    Task<IEnumerable<ArticleDto>> GetByAuthorAsync(int authorId);
    Task<ArticleDto> CreateAsync(CreateArticleDto dto);
    Task<ArticleDto> UpdateAsync(int id, UpdateArticleDto dto);
    Task DeleteAsync(int id);
}
