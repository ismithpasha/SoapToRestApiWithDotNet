namespace CoreWebApi.Application.DTOs.Articles;

public class CreateArticleDto
{
    public string Title { get; set; } = string.Empty;
    public string Summary { get; set; } = string.Empty;
    public string Content { get; set; } = string.Empty;
    public int AuthorId { get; set; }
    public int CategoryId { get; set; }
    public bool IsPublished { get; set; }
}
