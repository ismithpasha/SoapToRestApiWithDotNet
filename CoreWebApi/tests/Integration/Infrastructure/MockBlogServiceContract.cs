using CoreWebApi.Infrastructure.Soap.Contracts;
using CoreWebApi.Infrastructure.Soap.Types;

namespace CoreWebApi.Tests.Integration.Infrastructure;

/// <summary>
/// Stub SOAP client that returns canned responses for integration tests
/// without hitting the real WCF endpoint.
/// </summary>
public class MockBlogServiceContract : IBlogServiceContract
{
    public static readonly ArticleData SampleArticle = new()
    {
        Id           = 1,
        Title        = "Integration Test Article",
        Summary      = "Summary",
        Content      = "Content body",
        AuthorId     = 1,
        AuthorName   = "Test Author",
        CategoryId   = 1,
        CategoryName = "Tech",
        PublishedAt  = new DateTime(2024, 1, 1, 0, 0, 0, DateTimeKind.Utc),
        IsPublished  = true
    };

    public static readonly AuthorData SampleAuthor = new()
    {
        Id        = 1,
        FirstName = "Test",
        LastName  = "Author",
        Email     = "test@example.com",
        Bio       = "Tester",
        JoinedAt  = new DateTime(2023, 1, 1, 0, 0, 0, DateTimeKind.Utc)
    };

    public static readonly CategoryData SampleCategory = new()
    {
        Id          = 1,
        Name        = "Tech",
        Description = "Technology articles",
        Slug        = "tech"
    };

    public static readonly CommentData SampleComment = new()
    {
        Id          = 1,
        ArticleId   = 1,
        AuthorName  = "Commenter",
        AuthorEmail = "c@example.com",
        Content     = "Great!",
        PostedAt    = new DateTime(2024, 2, 1, 0, 0, 0, DateTimeKind.Utc),
        IsApproved  = true
    };

    public Task<ArticleListResponse> GetAllArticlesAsync() =>
        Task.FromResult(new ArticleListResponse
        {
            Success  = true,
            Articles = new ArrayOfArticleData { SampleArticle }
        });

    public Task<ArticleResponse> GetArticleByIdAsync(int id) =>
        Task.FromResult(id == 1
            ? new ArticleResponse { Success = true, Article = SampleArticle }
            : new ArticleResponse { Success = false, Message = "Not found" });

    public Task<ArticleListResponse> GetArticlesByCategoryAsync(int categoryId) =>
        Task.FromResult(new ArticleListResponse
        {
            Success  = true,
            Articles = new ArrayOfArticleData { SampleArticle }
        });

    public Task<ArticleListResponse> GetArticlesByAuthorAsync(int authorId) =>
        Task.FromResult(new ArticleListResponse
        {
            Success  = true,
            Articles = new ArrayOfArticleData { SampleArticle }
        });

    public Task<ArticleResponse> CreateArticleAsync(CreateArticleRequest request) =>
        Task.FromResult(new ArticleResponse
        {
            Success = true,
            Article = new ArticleData
            {
                Id           = 99,
                Title        = request.Title,
                Summary      = request.Summary,
                Content      = request.Content,
                AuthorId     = request.AuthorId,
                CategoryId   = request.CategoryId,
                IsPublished  = request.IsPublished,
                AuthorName   = "Test Author",
                CategoryName = "Tech",
                PublishedAt  = DateTime.UtcNow
            }
        });

    public Task<ArticleResponse> UpdateArticleAsync(UpdateArticleRequest request) =>
        Task.FromResult(new ArticleResponse
        {
            Success = true,
            Article = new ArticleData
            {
                Id           = request.Id,
                Title        = request.Title,
                Summary      = request.Summary,
                Content      = request.Content,
                CategoryId   = request.CategoryId,
                IsPublished  = request.IsPublished,
                AuthorName   = "Test Author",
                CategoryName = "Tech",
                PublishedAt  = DateTime.UtcNow
            }
        });

    public Task<ServiceResult> DeleteArticleAsync(int id) =>
        Task.FromResult(new ServiceResult { Success = id == 1, Message = id == 1 ? "Deleted" : "Not found" });

    public Task<AuthorListResponse> GetAllAuthorsAsync() =>
        Task.FromResult(new AuthorListResponse
        {
            Success = true,
            Authors = new ArrayOfAuthorData { SampleAuthor }
        });

    public Task<AuthorResponse> GetAuthorByIdAsync(int id) =>
        Task.FromResult(id == 1
            ? new AuthorResponse { Success = true, Author = SampleAuthor }
            : new AuthorResponse { Success = false, Message = "Not found" });

    public Task<AuthorResponse> CreateAuthorAsync(CreateAuthorRequest request) =>
        Task.FromResult(new AuthorResponse
        {
            Success = true,
            Author  = new AuthorData
            {
                Id        = 50,
                FirstName = request.FirstName,
                LastName  = request.LastName,
                Email     = request.Email,
                Bio       = request.Bio,
                JoinedAt  = DateTime.UtcNow
            }
        });

    public Task<ServiceResult> DeleteAuthorAsync(int id) =>
        Task.FromResult(new ServiceResult { Success = id == 1 });

    public Task<CategoryListResponse> GetAllCategoriesAsync() =>
        Task.FromResult(new CategoryListResponse
        {
            Success    = true,
            Categories = new ArrayOfCategoryData { SampleCategory }
        });

    public Task<CategoryResponse> GetCategoryByIdAsync(int id) =>
        Task.FromResult(id == 1
            ? new CategoryResponse { Success = true, Category = SampleCategory }
            : new CategoryResponse { Success = false, Message = "Not found" });

    public Task<CategoryResponse> CreateCategoryAsync(CreateCategoryRequest request) =>
        Task.FromResult(new CategoryResponse
        {
            Success  = true,
            Category = new CategoryData { Id = 20, Name = request.Name, Description = request.Description, Slug = request.Slug }
        });

    public Task<CommentListResponse> GetCommentsByArticleAsync(int articleId) =>
        Task.FromResult(new CommentListResponse
        {
            Success  = true,
            Comments = new ArrayOfCommentData { SampleComment }
        });

    public Task<CommentResponse> AddCommentAsync(AddCommentRequest request) =>
        Task.FromResult(new CommentResponse
        {
            Success = true,
            Comment = new CommentData
            {
                Id          = 100,
                ArticleId   = request.ArticleId,
                AuthorName  = request.AuthorName,
                AuthorEmail = request.AuthorEmail,
                Content     = request.Content,
                PostedAt    = DateTime.UtcNow,
                IsApproved  = false
            }
        });

    public Task<ServiceResult> ApproveCommentAsync(int id) =>
        Task.FromResult(new ServiceResult { Success = id == 1 });

    public Task<ServiceResult> DeleteCommentAsync(int id) =>
        Task.FromResult(new ServiceResult { Success = id == 1 });
}
