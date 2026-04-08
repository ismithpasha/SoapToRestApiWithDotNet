namespace CoreWebApi.Application.DTOs.Comments;

public class CommentDto
{
    public int Id { get; set; }
    public int ArticleId { get; set; }
    public string AuthorName { get; set; } = string.Empty;
    public string AuthorEmail { get; set; } = string.Empty;
    public string Content { get; set; } = string.Empty;
    public DateTime PostedAt { get; set; }
    public bool IsApproved { get; set; }
}
