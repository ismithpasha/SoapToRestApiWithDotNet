using System.Collections.Generic;
using WcfServiceBlogApp.Domain.Entities;

namespace WcfServiceBlogApp.Domain.Repositories
{
    public interface IArticleRepository
    {
        IEnumerable<Article> GetAll();
        Article GetById(int id);
        IEnumerable<Article> GetByCategory(int categoryId);
        IEnumerable<Article> GetByAuthor(int authorId);
        Article Add(Article article);
        Article Update(Article article);
        bool Delete(int id);
    }
}
