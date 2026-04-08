using System.ServiceModel;
using WcfServiceBlogApp.Contracts.DataContracts;

namespace WcfServiceBlogApp.Contracts.ServiceContracts
{
    [ServiceContract(Namespace = "http://WcfServiceBlogApp/BlogService")]
    public interface IBlogService
    {
        // --- Articles ---
        [OperationContract]
        ArticleListResponse GetAllArticles();

        [OperationContract]
        ArticleResponse GetArticleById(int id);

        [OperationContract]
        ArticleListResponse GetArticlesByCategory(int categoryId);

        [OperationContract]
        ArticleListResponse GetArticlesByAuthor(int authorId);

        [OperationContract]
        ArticleResponse CreateArticle(CreateArticleRequest request);

        [OperationContract]
        ArticleResponse UpdateArticle(UpdateArticleRequest request);

        [OperationContract]
        ServiceResult DeleteArticle(int id);

        // --- Authors ---
        [OperationContract]
        AuthorListResponse GetAllAuthors();

        [OperationContract]
        AuthorResponse GetAuthorById(int id);

        [OperationContract]
        AuthorResponse CreateAuthor(CreateAuthorRequest request);

        [OperationContract]
        ServiceResult DeleteAuthor(int id);

        // --- Categories ---
        [OperationContract]
        CategoryListResponse GetAllCategories();

        [OperationContract]
        CategoryResponse GetCategoryById(int id);

        [OperationContract]
        CategoryResponse CreateCategory(CreateCategoryRequest request);

        // --- Comments ---
        [OperationContract]
        CommentListResponse GetCommentsByArticle(int articleId);

        [OperationContract]
        CommentResponse AddComment(AddCommentRequest request);

        [OperationContract]
        ServiceResult ApproveComment(int id);

        [OperationContract]
        ServiceResult DeleteComment(int id);
    }
}
