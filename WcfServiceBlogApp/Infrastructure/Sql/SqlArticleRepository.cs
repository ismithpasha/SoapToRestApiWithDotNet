using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using WcfServiceBlogApp.Domain.Entities;
using WcfServiceBlogApp.Domain.Repositories;

namespace WcfServiceBlogApp.Infrastructure.Sql
{
    public class SqlArticleRepository : IArticleRepository
    {
        public IEnumerable<Article> GetAll()
        {
            var list = new List<Article>();
            using (var conn = DbConnectionFactory.Create())
            using (var cmd = new SqlCommand(
                "SELECT * FROM Articles ORDER BY PublishedAt DESC", conn))
            {
                conn.Open();
                using (var r = cmd.ExecuteReader())
                    while (r.Read()) list.Add(Map(r));
            }
            return list;
        }

        public Article GetById(int id)
        {
            using (var conn = DbConnectionFactory.Create())
            using (var cmd = new SqlCommand(
                "SELECT * FROM Articles WHERE Id = @Id", conn))
            {
                cmd.Parameters.AddWithValue("@Id", id);
                conn.Open();
                using (var r = cmd.ExecuteReader())
                    return r.Read() ? Map(r) : null;
            }
        }

        public IEnumerable<Article> GetByCategory(int categoryId)
        {
            var list = new List<Article>();
            using (var conn = DbConnectionFactory.Create())
            using (var cmd = new SqlCommand(
                "SELECT * FROM Articles WHERE CategoryId = @CategoryId ORDER BY PublishedAt DESC", conn))
            {
                cmd.Parameters.AddWithValue("@CategoryId", categoryId);
                conn.Open();
                using (var r = cmd.ExecuteReader())
                    while (r.Read()) list.Add(Map(r));
            }
            return list;
        }

        public IEnumerable<Article> GetByAuthor(int authorId)
        {
            var list = new List<Article>();
            using (var conn = DbConnectionFactory.Create())
            using (var cmd = new SqlCommand(
                "SELECT * FROM Articles WHERE AuthorId = @AuthorId ORDER BY PublishedAt DESC", conn))
            {
                cmd.Parameters.AddWithValue("@AuthorId", authorId);
                conn.Open();
                using (var r = cmd.ExecuteReader())
                    while (r.Read()) list.Add(Map(r));
            }
            return list;
        }

        public Article Add(Article article)
        {
            const string sql = @"
INSERT INTO Articles (Title, Summary, Content, AuthorId, CategoryId, PublishedAt, IsPublished)
VALUES (@Title, @Summary, @Content, @AuthorId, @CategoryId, @PublishedAt, @IsPublished);
SELECT CAST(SCOPE_IDENTITY() AS INT);";

            using (var conn = DbConnectionFactory.Create())
            using (var cmd = new SqlCommand(sql, conn))
            {
                var now = DateTime.UtcNow;
                cmd.Parameters.AddWithValue("@Title",       (object)article.Title       ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@Summary",     (object)article.Summary     ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@Content",     (object)article.Content     ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@AuthorId",    article.AuthorId);
                cmd.Parameters.AddWithValue("@CategoryId",  article.CategoryId);
                cmd.Parameters.AddWithValue("@PublishedAt", now);
                cmd.Parameters.AddWithValue("@IsPublished", article.IsPublished);
                conn.Open();
                article.Id          = (int)cmd.ExecuteScalar();
                article.PublishedAt = now;
            }
            return article;
        }

        public Article Update(Article article)
        {
            const string sql = @"
UPDATE Articles
SET Title       = @Title,
    Summary     = @Summary,
    Content     = @Content,
    CategoryId  = @CategoryId,
    IsPublished = @IsPublished,
    UpdatedAt   = @UpdatedAt
WHERE Id = @Id";

            using (var conn = DbConnectionFactory.Create())
            using (var cmd = new SqlCommand(sql, conn))
            {
                var now = DateTime.UtcNow;
                cmd.Parameters.AddWithValue("@Id",          article.Id);
                cmd.Parameters.AddWithValue("@Title",       (object)article.Title   ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@Summary",     (object)article.Summary ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@Content",     (object)article.Content ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@CategoryId",  article.CategoryId);
                cmd.Parameters.AddWithValue("@IsPublished", article.IsPublished);
                cmd.Parameters.AddWithValue("@UpdatedAt",   now);
                conn.Open();
                cmd.ExecuteNonQuery();
                article.UpdatedAt = now;
            }
            return article;
        }

        public bool Delete(int id)
        {
            using (var conn = DbConnectionFactory.Create())
            using (var cmd = new SqlCommand("DELETE FROM Articles WHERE Id = @Id", conn))
            {
                cmd.Parameters.AddWithValue("@Id", id);
                conn.Open();
                return cmd.ExecuteNonQuery() > 0;
            }
        }

        private static Article Map(SqlDataReader r) => new Article
        {
            Id          = r.GetInt32(r.GetOrdinal("Id")),
            Title       = r["Title"]   as string,
            Summary     = r["Summary"] as string,
            Content     = r["Content"] as string,
            AuthorId    = r.GetInt32(r.GetOrdinal("AuthorId")),
            CategoryId  = r.GetInt32(r.GetOrdinal("CategoryId")),
            PublishedAt = r.GetDateTime(r.GetOrdinal("PublishedAt")),
            UpdatedAt   = r["UpdatedAt"] == DBNull.Value
                              ? (DateTime?)null
                              : r.GetDateTime(r.GetOrdinal("UpdatedAt")),
            IsPublished = r.GetBoolean(r.GetOrdinal("IsPublished"))
        };
    }
}
