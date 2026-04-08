using System.ServiceModel;
using CoreWebApi.Infrastructure.Soap.Types;

namespace CoreWebApi.Infrastructure.Soap.Contracts;

[ServiceContract(Namespace = "http://WcfServiceBlogApp/BlogService", ConfigurationName = "IBlogService")]
public interface IBlogServiceContract
{
    [OperationContract(Action = "http://WcfServiceBlogApp/BlogService/IBlogService/GetAllArticles",
                       ReplyAction = "http://WcfServiceBlogApp/BlogService/IBlogService/GetAllArticlesResponse")]
    Task<ArticleListResponse> GetAllArticlesAsync();

    [OperationContract(Action = "http://WcfServiceBlogApp/BlogService/IBlogService/GetArticleById",
                       ReplyAction = "http://WcfServiceBlogApp/BlogService/IBlogService/GetArticleByIdResponse")]
    Task<ArticleResponse> GetArticleByIdAsync(int id);

    [OperationContract(Action = "http://WcfServiceBlogApp/BlogService/IBlogService/GetArticlesByCategory",
                       ReplyAction = "http://WcfServiceBlogApp/BlogService/IBlogService/GetArticlesByCategoryResponse")]
    Task<ArticleListResponse> GetArticlesByCategoryAsync(int categoryId);

    [OperationContract(Action = "http://WcfServiceBlogApp/BlogService/IBlogService/GetArticlesByAuthor",
                       ReplyAction = "http://WcfServiceBlogApp/BlogService/IBlogService/GetArticlesByAuthorResponse")]
    Task<ArticleListResponse> GetArticlesByAuthorAsync(int authorId);

    [OperationContract(Action = "http://WcfServiceBlogApp/BlogService/IBlogService/CreateArticle",
                       ReplyAction = "http://WcfServiceBlogApp/BlogService/IBlogService/CreateArticleResponse")]
    Task<ArticleResponse> CreateArticleAsync(CreateArticleRequest request);

    [OperationContract(Action = "http://WcfServiceBlogApp/BlogService/IBlogService/UpdateArticle",
                       ReplyAction = "http://WcfServiceBlogApp/BlogService/IBlogService/UpdateArticleResponse")]
    Task<ArticleResponse> UpdateArticleAsync(UpdateArticleRequest request);

    [OperationContract(Action = "http://WcfServiceBlogApp/BlogService/IBlogService/DeleteArticle",
                       ReplyAction = "http://WcfServiceBlogApp/BlogService/IBlogService/DeleteArticleResponse")]
    Task<ServiceResult> DeleteArticleAsync(int id);

    [OperationContract(Action = "http://WcfServiceBlogApp/BlogService/IBlogService/GetAllAuthors",
                       ReplyAction = "http://WcfServiceBlogApp/BlogService/IBlogService/GetAllAuthorsResponse")]
    Task<AuthorListResponse> GetAllAuthorsAsync();

    [OperationContract(Action = "http://WcfServiceBlogApp/BlogService/IBlogService/GetAuthorById",
                       ReplyAction = "http://WcfServiceBlogApp/BlogService/IBlogService/GetAuthorByIdResponse")]
    Task<AuthorResponse> GetAuthorByIdAsync(int id);

    [OperationContract(Action = "http://WcfServiceBlogApp/BlogService/IBlogService/CreateAuthor",
                       ReplyAction = "http://WcfServiceBlogApp/BlogService/IBlogService/CreateAuthorResponse")]
    Task<AuthorResponse> CreateAuthorAsync(CreateAuthorRequest request);

    [OperationContract(Action = "http://WcfServiceBlogApp/BlogService/IBlogService/DeleteAuthor",
                       ReplyAction = "http://WcfServiceBlogApp/BlogService/IBlogService/DeleteAuthorResponse")]
    Task<ServiceResult> DeleteAuthorAsync(int id);

    [OperationContract(Action = "http://WcfServiceBlogApp/BlogService/IBlogService/GetAllCategories",
                       ReplyAction = "http://WcfServiceBlogApp/BlogService/IBlogService/GetAllCategoriesResponse")]
    Task<CategoryListResponse> GetAllCategoriesAsync();

    [OperationContract(Action = "http://WcfServiceBlogApp/BlogService/IBlogService/GetCategoryById",
                       ReplyAction = "http://WcfServiceBlogApp/BlogService/IBlogService/GetCategoryByIdResponse")]
    Task<CategoryResponse> GetCategoryByIdAsync(int id);

    [OperationContract(Action = "http://WcfServiceBlogApp/BlogService/IBlogService/CreateCategory",
                       ReplyAction = "http://WcfServiceBlogApp/BlogService/IBlogService/CreateCategoryResponse")]
    Task<CategoryResponse> CreateCategoryAsync(CreateCategoryRequest request);

    [OperationContract(Action = "http://WcfServiceBlogApp/BlogService/IBlogService/GetCommentsByArticle",
                       ReplyAction = "http://WcfServiceBlogApp/BlogService/IBlogService/GetCommentsByArticleResponse")]
    Task<CommentListResponse> GetCommentsByArticleAsync(int articleId);

    [OperationContract(Action = "http://WcfServiceBlogApp/BlogService/IBlogService/AddComment",
                       ReplyAction = "http://WcfServiceBlogApp/BlogService/IBlogService/AddCommentResponse")]
    Task<CommentResponse> AddCommentAsync(AddCommentRequest request);

    [OperationContract(Action = "http://WcfServiceBlogApp/BlogService/IBlogService/ApproveComment",
                       ReplyAction = "http://WcfServiceBlogApp/BlogService/IBlogService/ApproveCommentResponse")]
    Task<ServiceResult> ApproveCommentAsync(int id);

    [OperationContract(Action = "http://WcfServiceBlogApp/BlogService/IBlogService/DeleteComment",
                       ReplyAction = "http://WcfServiceBlogApp/BlogService/IBlogService/DeleteCommentResponse")]
    Task<ServiceResult> DeleteCommentAsync(int id);
}
