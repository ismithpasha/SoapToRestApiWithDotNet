using System.Collections.Generic;
using WcfServiceBlogApp.Domain.Entities;

namespace WcfServiceBlogApp.Domain.Repositories
{
    public interface IAuthorRepository
    {
        IEnumerable<Author> GetAll();
        Author GetById(int id);
        Author GetByEmail(string email);
        Author Add(Author author);
        bool Delete(int id);
    }
}
