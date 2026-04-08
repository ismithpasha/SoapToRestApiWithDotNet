using System.Collections.Generic;
using WcfServiceBlogApp.Domain.Entities;

namespace WcfServiceBlogApp.Domain.Repositories
{
    public interface ICategoryRepository
    {
        IEnumerable<Category> GetAll();
        Category GetById(int id);
        Category GetBySlug(string slug);
        Category Add(Category category);
        bool Delete(int id);
    }
}
