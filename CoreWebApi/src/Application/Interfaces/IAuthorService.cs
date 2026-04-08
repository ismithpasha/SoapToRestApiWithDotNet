using CoreWebApi.Application.DTOs.Authors;

namespace CoreWebApi.Application.Interfaces;

public interface IAuthorService
{
    Task<IEnumerable<AuthorDto>> GetAllAsync();
    Task<AuthorDto> GetByIdAsync(int id);
    Task<AuthorDto> CreateAsync(CreateAuthorDto dto);
    Task DeleteAsync(int id);
}
