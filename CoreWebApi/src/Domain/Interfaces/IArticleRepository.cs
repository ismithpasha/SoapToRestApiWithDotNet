using CoreWebApi.Domain.Entities;

namespace CoreWebApi.Domain.Interfaces;

public interface IArticleRepository
{
    Task<IEnumerable<Article>> GetAllAsync();
    Task<Article?> GetByIdAsync(int id);
    Task<IEnumerable<Article>> GetByCategoryAsync(int categoryId);
    Task<IEnumerable<Article>> GetByAuthorAsync(int authorId);
    Task<Article> CreateAsync(Article article);
    Task<Article> UpdateAsync(Article article);
    Task<bool> DeleteAsync(int id);
}
