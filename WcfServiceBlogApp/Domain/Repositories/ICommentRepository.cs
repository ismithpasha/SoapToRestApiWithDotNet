using System.Collections.Generic;
using WcfServiceBlogApp.Domain.Entities;

namespace WcfServiceBlogApp.Domain.Repositories
{
    public interface ICommentRepository
    {
        IEnumerable<Comment> GetByArticle(int articleId);
        Comment GetById(int id);
        Comment Add(Comment comment);
        bool Delete(int id);
        bool Approve(int id);
    }
}
