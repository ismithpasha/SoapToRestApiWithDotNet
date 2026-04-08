using CoreWebApi.Domain.Entities;

namespace CoreWebApi.Domain.Interfaces;

public interface IAuthorRepository
{
    Task<IEnumerable<Author>> GetAllAsync();
    Task<Author?> GetByIdAsync(int id);
    Task<Author> CreateAsync(Author author);
    Task<bool> DeleteAsync(int id);
}
