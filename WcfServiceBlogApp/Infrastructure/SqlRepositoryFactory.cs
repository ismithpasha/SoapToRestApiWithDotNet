using WcfServiceBlogApp.Domain.Repositories;
using WcfServiceBlogApp.Infrastructure.Sql;

namespace WcfServiceBlogApp.Infrastructure
{
    public static class SqlRepositoryFactory
    {
        public static IArticleRepository  ArticleRepository  { get; } = new SqlArticleRepository();
        public static IAuthorRepository   AuthorRepository   { get; } = new SqlAuthorRepository();
        public static ICategoryRepository CategoryRepository { get; } = new SqlCategoryRepository();
        public static ICommentRepository  CommentRepository  { get; } = new SqlCommentRepository();
    }
}
