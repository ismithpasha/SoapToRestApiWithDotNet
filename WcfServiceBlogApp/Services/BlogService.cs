using System.Linq;
using WcfServiceBlogApp.Contracts.DataContracts;
using WcfServiceBlogApp.Contracts.ServiceContracts;
using WcfServiceBlogApp.Domain.Entities;
using WcfServiceBlogApp.Domain.Repositories;
using WcfServiceBlogApp.Infrastructure;

namespace WcfServiceBlogApp.Services
{
    public class BlogService : IBlogService
    {
        private readonly IArticleRepository _articleRepository;
        private readonly IAuthorRepository _authorRepository;
        private readonly ICategoryRepository _categoryRepository;
        private readonly ICommentRepository _commentRepository;

        public BlogService()
            : this(
                SqlRepositoryFactory.ArticleRepository,
                SqlRepositoryFactory.AuthorRepository,
                SqlRepositoryFactory.CategoryRepository,
                SqlRepositoryFactory.CommentRepository)
        {
        }

        public BlogService(
            IArticleRepository articleRepository,
            IAuthorRepository authorRepository,
            ICategoryRepository categoryRepository,
            ICommentRepository commentRepository)
        {
            _articleRepository = articleRepository;
            _authorRepository = authorRepository;
            _categoryRepository = categoryRepository;
            _commentRepository = commentRepository;
        }

        // ── Articles ─────────────────────────────────────────────────────────

        public ArticleListResponse GetAllArticles()
        {
            var articles = _articleRepository.GetAll().Select(MapToArticleData).ToList();
            return new ArticleListResponse { Success = true, Articles = articles };
        }

        public ArticleResponse GetArticleById(int id)
        {
            var article = _articleRepository.GetById(id);
            if (article == null)
                return new ArticleResponse { Success = false, Message = $"Article {id} not found." };
            return new ArticleResponse { Success = true, Article = MapToArticleData(article) };
        }

        public ArticleListResponse GetArticlesByCategory(int categoryId)
        {
            var articles = _articleRepository.GetByCategory(categoryId).Select(MapToArticleData).ToList();
            return new ArticleListResponse { Success = true, Articles = articles };
        }

        public ArticleListResponse GetArticlesByAuthor(int authorId)
        {
            var articles = _articleRepository.GetByAuthor(authorId).Select(MapToArticleData).ToList();
            return new ArticleListResponse { Success = true, Articles = articles };
        }

        public ArticleResponse CreateArticle(CreateArticleRequest request)
        {
            if (request == null)
                return new ArticleResponse { Success = false, Message = "Request cannot be null." };
            if (string.IsNullOrWhiteSpace(request.Title))
                return new ArticleResponse { Success = false, Message = "Title is required." };
            if (_authorRepository.GetById(request.AuthorId) == null)
                return new ArticleResponse { Success = false, Message = $"Author {request.AuthorId} not found." };
            if (_categoryRepository.GetById(request.CategoryId) == null)
                return new ArticleResponse { Success = false, Message = $"Category {request.CategoryId} not found." };

            var article = new Article
            {
                Title = request.Title,
                Summary = request.Summary,
                Content = request.Content,
                AuthorId = request.AuthorId,
                CategoryId = request.CategoryId,
                IsPublished = request.IsPublished
            };
            var created = _articleRepository.Add(article);
            return new ArticleResponse { Success = true, Message = "Article created.", Article = MapToArticleData(created) };
        }

        public ArticleResponse UpdateArticle(UpdateArticleRequest request)
        {
            if (request == null)
                return new ArticleResponse { Success = false, Message = "Request cannot be null." };
            if (_articleRepository.GetById(request.Id) == null)
                return new ArticleResponse { Success = false, Message = $"Article {request.Id} not found." };

            var article = new Article
            {
                Id = request.Id,
                Title = request.Title,
                Summary = request.Summary,
                Content = request.Content,
                CategoryId = request.CategoryId,
                IsPublished = request.IsPublished
            };
            var updated = _articleRepository.Update(article);
            return new ArticleResponse { Success = true, Message = "Article updated.", Article = MapToArticleData(updated) };
        }

        public ServiceResult DeleteArticle(int id)
        {
            return _articleRepository.Delete(id)
                ? new ServiceResult { Success = true, Message = "Article deleted." }
                : new ServiceResult { Success = false, Message = $"Article {id} not found." };
        }

        // ── Authors ──────────────────────────────────────────────────────────

        public AuthorListResponse GetAllAuthors()
        {
            var authors = _authorRepository.GetAll().Select(MapToAuthorData).ToList();
            return new AuthorListResponse { Success = true, Authors = authors };
        }

        public AuthorResponse GetAuthorById(int id)
        {
            var author = _authorRepository.GetById(id);
            if (author == null)
                return new AuthorResponse { Success = false, Message = $"Author {id} not found." };
            return new AuthorResponse { Success = true, Author = MapToAuthorData(author) };
        }

        public AuthorResponse CreateAuthor(CreateAuthorRequest request)
        {
            if (request == null)
                return new AuthorResponse { Success = false, Message = "Request cannot be null." };
            if (string.IsNullOrWhiteSpace(request.Email))
                return new AuthorResponse { Success = false, Message = "Email is required." };
            if (_authorRepository.GetByEmail(request.Email) != null)
                return new AuthorResponse { Success = false, Message = "An author with this email already exists." };

            var author = new Author
            {
                FirstName = request.FirstName,
                LastName = request.LastName,
                Email = request.Email,
                Bio = request.Bio
            };
            var created = _authorRepository.Add(author);
            return new AuthorResponse { Success = true, Message = "Author created.", Author = MapToAuthorData(created) };
        }

        public ServiceResult DeleteAuthor(int id)
        {
            return _authorRepository.Delete(id)
                ? new ServiceResult { Success = true, Message = "Author deleted." }
                : new ServiceResult { Success = false, Message = $"Author {id} not found." };
        }

        // ── Categories ───────────────────────────────────────────────────────

        public CategoryListResponse GetAllCategories()
        {
            var categories = _categoryRepository.GetAll().Select(MapToCategoryData).ToList();
            return new CategoryListResponse { Success = true, Categories = categories };
        }

        public CategoryResponse GetCategoryById(int id)
        {
            var category = _categoryRepository.GetById(id);
            if (category == null)
                return new CategoryResponse { Success = false, Message = $"Category {id} not found." };
            return new CategoryResponse { Success = true, Category = MapToCategoryData(category) };
        }

        public CategoryResponse CreateCategory(CreateCategoryRequest request)
        {
            if (request == null)
                return new CategoryResponse { Success = false, Message = "Request cannot be null." };
            if (string.IsNullOrWhiteSpace(request.Name))
                return new CategoryResponse { Success = false, Message = "Category name is required." };
            if (!string.IsNullOrWhiteSpace(request.Slug) && _categoryRepository.GetBySlug(request.Slug) != null)
                return new CategoryResponse { Success = false, Message = "A category with this slug already exists." };

            var category = new Category
            {
                Name = request.Name,
                Description = request.Description,
                Slug = request.Slug
            };
            var created = _categoryRepository.Add(category);
            return new CategoryResponse { Success = true, Message = "Category created.", Category = MapToCategoryData(created) };
        }

        // ── Comments ─────────────────────────────────────────────────────────

        public CommentListResponse GetCommentsByArticle(int articleId)
        {
            var comments = _commentRepository.GetByArticle(articleId).Select(MapToCommentData).ToList();
            return new CommentListResponse { Success = true, Comments = comments };
        }

        public CommentResponse AddComment(AddCommentRequest request)
        {
            if (request == null)
                return new CommentResponse { Success = false, Message = "Request cannot be null." };
            if (_articleRepository.GetById(request.ArticleId) == null)
                return new CommentResponse { Success = false, Message = $"Article {request.ArticleId} not found." };
            if (string.IsNullOrWhiteSpace(request.Content))
                return new CommentResponse { Success = false, Message = "Comment content is required." };

            var comment = new Comment
            {
                ArticleId = request.ArticleId,
                AuthorName = request.AuthorName,
                AuthorEmail = request.AuthorEmail,
                Content = request.Content
            };
            var created = _commentRepository.Add(comment);
            return new CommentResponse { Success = true, Message = "Comment submitted and pending approval.", Comment = MapToCommentData(created) };
        }

        public ServiceResult ApproveComment(int id)
        {
            return _commentRepository.Approve(id)
                ? new ServiceResult { Success = true, Message = "Comment approved." }
                : new ServiceResult { Success = false, Message = $"Comment {id} not found." };
        }

        public ServiceResult DeleteComment(int id)
        {
            return _commentRepository.Delete(id)
                ? new ServiceResult { Success = true, Message = "Comment deleted." }
                : new ServiceResult { Success = false, Message = $"Comment {id} not found." };
        }

        // ── Mappers ──────────────────────────────────────────────────────────

        private ArticleData MapToArticleData(Article article)
        {
            var author = _authorRepository.GetById(article.AuthorId);
            var category = _categoryRepository.GetById(article.CategoryId);
            return new ArticleData
            {
                Id = article.Id,
                Title = article.Title,
                Summary = article.Summary,
                Content = article.Content,
                AuthorId = article.AuthorId,
                AuthorName = author != null ? $"{author.FirstName} {author.LastName}" : string.Empty,
                CategoryId = article.CategoryId,
                CategoryName = category != null ? category.Name : string.Empty,
                PublishedAt = article.PublishedAt,
                IsPublished = article.IsPublished
            };
        }

        private static AuthorData MapToAuthorData(Author author)
        {
            return new AuthorData
            {
                Id = author.Id,
                FirstName = author.FirstName,
                LastName = author.LastName,
                Email = author.Email,
                Bio = author.Bio,
                JoinedAt = author.JoinedAt
            };
        }

        private static CategoryData MapToCategoryData(Category category)
        {
            return new CategoryData
            {
                Id = category.Id,
                Name = category.Name,
                Description = category.Description,
                Slug = category.Slug
            };
        }

        private static CommentData MapToCommentData(Comment comment)
        {
            return new CommentData
            {
                Id = comment.Id,
                ArticleId = comment.ArticleId,
                AuthorName = comment.AuthorName,
                AuthorEmail = comment.AuthorEmail,
                Content = comment.Content,
                PostedAt = comment.PostedAt,
                IsApproved = comment.IsApproved
            };
        }
    }
}
