using System;
using System.Collections.Generic;
using System.Linq;
using WcfServiceBlogApp.Domain.Entities;
using WcfServiceBlogApp.Domain.Repositories;

namespace WcfServiceBlogApp.Infrastructure.Repositories
{
    public class InMemoryAuthorRepository : IAuthorRepository
    {
        private readonly List<Author> _authors;
        private int _nextId;

        public InMemoryAuthorRepository()
        {
            _nextId = 1;
            _authors = new List<Author>
            {
                new Author { Id = _nextId++, FirstName = "Alice", LastName = "Johnson", Email = "alice@blogapp.com", Bio = "Senior software engineer and tech blogger.", JoinedAt = DateTime.UtcNow.AddYears(-2) },
                new Author { Id = _nextId++, FirstName = "Bob", LastName = "Smith", Email = "bob@blogapp.com", Bio = "Software architect with a passion for clean code.", JoinedAt = DateTime.UtcNow.AddYears(-1) }
            };
        }

        public IEnumerable<Author> GetAll() => _authors.AsReadOnly();

        public Author GetById(int id) => _authors.FirstOrDefault(a => a.Id == id);

        public Author GetByEmail(string email) =>
            _authors.FirstOrDefault(a => a.Email.Equals(email, StringComparison.OrdinalIgnoreCase));

        public Author Add(Author author)
        {
            author.Id = _nextId++;
            author.JoinedAt = DateTime.UtcNow;
            _authors.Add(author);
            return author;
        }

        public bool Delete(int id)
        {
            var author = _authors.FirstOrDefault(a => a.Id == id);
            if (author == null) return false;
            _authors.Remove(author);
            return true;
        }
    }
}
