using System;
using System.Collections.Generic;
using System.Linq;
using WcfServiceBlogApp.Domain.Entities;
using WcfServiceBlogApp.Domain.Repositories;

namespace WcfServiceBlogApp.Infrastructure.Repositories
{
    public class InMemoryCategoryRepository : ICategoryRepository
    {
        private readonly List<Category> _categories;
        private int _nextId;

        public InMemoryCategoryRepository()
        {
            _nextId = 1;
            _categories = new List<Category>
            {
                new Category { Id = _nextId++, Name = "Technology", Description = "Articles about software and technology.", Slug = "technology" },
                new Category { Id = _nextId++, Name = "Architecture", Description = "Software design and architecture patterns.", Slug = "architecture" },
                new Category { Id = _nextId++, Name = "Tutorials", Description = "Step-by-step programming tutorials.", Slug = "tutorials" }
            };
        }

        public IEnumerable<Category> GetAll() => _categories.AsReadOnly();

        public Category GetById(int id) => _categories.FirstOrDefault(c => c.Id == id);

        public Category GetBySlug(string slug) =>
            _categories.FirstOrDefault(c => c.Slug.Equals(slug, StringComparison.OrdinalIgnoreCase));

        public Category Add(Category category)
        {
            category.Id = _nextId++;
            _categories.Add(category);
            return category;
        }

        public bool Delete(int id)
        {
            var category = _categories.FirstOrDefault(c => c.Id == id);
            if (category == null) return false;
            _categories.Remove(category);
            return true;
        }
    }
}
