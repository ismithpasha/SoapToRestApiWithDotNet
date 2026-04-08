using System;
using System.Collections.Generic;
using System.Linq;
using WcfServiceBlogApp.Domain.Entities;
using WcfServiceBlogApp.Domain.Repositories;

namespace WcfServiceBlogApp.Infrastructure.Repositories
{
    public class InMemoryArticleRepository : IArticleRepository
    {
        private readonly List<Article> _articles;
        private int _nextId;

        public InMemoryArticleRepository()
        {
            _nextId = 1;
            _articles = new List<Article>
            {
                new Article { Id = _nextId++, Title = "Getting Started with WCF", Summary = "An introduction to Windows Communication Foundation.", Content = "WCF is a framework for building service-oriented applications using the SOAP protocol...", AuthorId = 1, CategoryId = 1, PublishedAt = DateTime.UtcNow.AddDays(-10), IsPublished = true },
                new Article { Id = _nextId++, Title = "Clean Architecture Principles", Summary = "How to structure your codebase for long-term maintainability.", Content = "Clean architecture separates concerns into distinct layers with clear boundaries...", AuthorId = 2, CategoryId = 2, PublishedAt = DateTime.UtcNow.AddDays(-5), IsPublished = true },
                new Article { Id = _nextId++, Title = "SOAP vs REST: When to Use Each", Summary = "A practical comparison of SOAP and REST API styles.", Content = "SOAP provides strict, schema-driven contracts while REST trades formality for flexibility...", AuthorId = 1, CategoryId = 1, PublishedAt = DateTime.UtcNow.AddDays(-2), IsPublished = true }
            };
        }

        public IEnumerable<Article> GetAll() => _articles.AsReadOnly();

        public Article GetById(int id) => _articles.FirstOrDefault(a => a.Id == id);

        public IEnumerable<Article> GetByCategory(int categoryId) =>
            _articles.Where(a => a.CategoryId == categoryId);

        public IEnumerable<Article> GetByAuthor(int authorId) =>
            _articles.Where(a => a.AuthorId == authorId);

        public Article Add(Article article)
        {
            article.Id = _nextId++;
            article.PublishedAt = DateTime.UtcNow;
            _articles.Add(article);
            return article;
        }

        public Article Update(Article article)
        {
            var existing = _articles.FirstOrDefault(a => a.Id == article.Id);
            if (existing == null) return null;
            existing.Title = article.Title;
            existing.Summary = article.Summary;
            existing.Content = article.Content;
            existing.CategoryId = article.CategoryId;
            existing.IsPublished = article.IsPublished;
            existing.UpdatedAt = DateTime.UtcNow;
            return existing;
        }

        public bool Delete(int id)
        {
            var article = _articles.FirstOrDefault(a => a.Id == id);
            if (article == null) return false;
            _articles.Remove(article);
            return true;
        }
    }
}
