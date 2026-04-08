using CoreWebApi.Domain.Entities;

namespace CoreWebApi.Domain.Interfaces;

public interface ICommentRepository
{
    Task<IEnumerable<Comment>> GetByArticleAsync(int articleId);
    Task<Comment> AddAsync(Comment comment);
    Task<bool> ApproveAsync(int id);
    Task<bool> DeleteAsync(int id);
}
