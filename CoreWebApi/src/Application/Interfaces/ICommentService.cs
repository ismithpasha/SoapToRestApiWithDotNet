using CoreWebApi.Application.DTOs.Comments;

namespace CoreWebApi.Application.Interfaces;

public interface ICommentService
{
    Task<IEnumerable<CommentDto>> GetByArticleAsync(int articleId);
    Task<CommentDto> AddAsync(AddCommentDto dto);
    Task ApproveAsync(int id);
    Task DeleteAsync(int id);
}
