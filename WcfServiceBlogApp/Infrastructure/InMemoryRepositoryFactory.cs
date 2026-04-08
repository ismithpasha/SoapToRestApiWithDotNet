using WcfServiceBlogApp.Domain.Repositories;
using WcfServiceBlogApp.Infrastructure.Repositories;

namespace WcfServiceBlogApp.Infrastructure
{
    public static class InMemoryRepositoryFactory
    {
        private static readonly IArticleRepository _articleRepository = new InMemoryArticleRepository();
        private static readonly IAuthorRepository _authorRepository = new InMemoryAuthorRepository();
        private static readonly ICategoryRepository _categoryRepository = new InMemoryCategoryRepository();
        private static readonly ICommentRepository _commentRepository = new InMemoryCommentRepository();

        public static IArticleRepository ArticleRepository => _articleRepository;
        public static IAuthorRepository AuthorRepository => _authorRepository;
        public static ICategoryRepository CategoryRepository => _categoryRepository;
        public static ICommentRepository CommentRepository => _commentRepository;
    }
}
