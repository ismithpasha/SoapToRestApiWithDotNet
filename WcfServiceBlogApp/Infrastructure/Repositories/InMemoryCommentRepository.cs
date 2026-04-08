using System;
using System.Collections.Generic;
using System.Linq;
using WcfServiceBlogApp.Domain.Entities;
using WcfServiceBlogApp.Domain.Repositories;

namespace WcfServiceBlogApp.Infrastructure.Repositories
{
    public class InMemoryCommentRepository : ICommentRepository
    {
        private readonly List<Comment> _comments;
        private int _nextId;

        public InMemoryCommentRepository()
        {
            _nextId = 1;
            _comments = new List<Comment>
            {
                new Comment { Id = _nextId++, ArticleId = 1, AuthorName = "Charlie", AuthorEmail = "charlie@example.com", Content = "Great introduction to WCF!", PostedAt = DateTime.UtcNow.AddDays(-9), IsApproved = true },
                new Comment { Id = _nextId++, ArticleId = 1, AuthorName = "Diana", AuthorEmail = "diana@example.com", Content = "Very helpful, thanks for writing this!", PostedAt = DateTime.UtcNow.AddDays(-8), IsApproved = true },
                new Comment { Id = _nextId++, ArticleId = 2, AuthorName = "Eve", AuthorEmail = "eve@example.com", Content = "Clean architecture is a game changer for large projects.", PostedAt = DateTime.UtcNow.AddDays(-4), IsApproved = true }
            };
        }

        public IEnumerable<Comment> GetByArticle(int articleId) =>
            _comments.Where(c => c.ArticleId == articleId);

        public Comment GetById(int id) => _comments.FirstOrDefault(c => c.Id == id);

        public Comment Add(Comment comment)
        {
            comment.Id = _nextId++;
            comment.PostedAt = DateTime.UtcNow;
            comment.IsApproved = false;
            _comments.Add(comment);
            return comment;
        }

        public bool Delete(int id)
        {
            var comment = _comments.FirstOrDefault(c => c.Id == id);
            if (comment == null) return false;
            _comments.Remove(comment);
            return true;
        }

        public bool Approve(int id)
        {
            var comment = _comments.FirstOrDefault(c => c.Id == id);
            if (comment == null) return false;
            comment.IsApproved = true;
            return true;
        }
    }
}
