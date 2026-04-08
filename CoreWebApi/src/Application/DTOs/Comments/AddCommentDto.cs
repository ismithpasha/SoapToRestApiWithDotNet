namespace CoreWebApi.Application.DTOs.Comments;

public class AddCommentDto
{
    public int ArticleId { get; set; }
    public string AuthorName { get; set; } = string.Empty;
    public string AuthorEmail { get; set; } = string.Empty;
    public string Content { get; set; } = string.Empty;
}
