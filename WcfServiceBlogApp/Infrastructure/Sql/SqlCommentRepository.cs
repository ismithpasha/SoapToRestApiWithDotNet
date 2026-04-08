using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using WcfServiceBlogApp.Domain.Entities;
using WcfServiceBlogApp.Domain.Repositories;

namespace WcfServiceBlogApp.Infrastructure.Sql
{
    public class SqlCommentRepository : ICommentRepository
    {
        public IEnumerable<Comment> GetByArticle(int articleId)
        {
            var list = new List<Comment>();
            using (var conn = DbConnectionFactory.Create())
            using (var cmd = new SqlCommand(
                "SELECT * FROM Comments WHERE ArticleId = @ArticleId ORDER BY PostedAt DESC", conn))
            {
                cmd.Parameters.AddWithValue("@ArticleId", articleId);
                conn.Open();
                using (var r = cmd.ExecuteReader())
                    while (r.Read()) list.Add(Map(r));
            }
            return list;
        }

        public Comment GetById(int id)
        {
            using (var conn = DbConnectionFactory.Create())
            using (var cmd = new SqlCommand(
                "SELECT * FROM Comments WHERE Id = @Id", conn))
            {
                cmd.Parameters.AddWithValue("@Id", id);
                conn.Open();
                using (var r = cmd.ExecuteReader())
                    return r.Read() ? Map(r) : null;
            }
        }

        public Comment Add(Comment comment)
        {
            const string sql = @"
INSERT INTO Comments (ArticleId, AuthorName, AuthorEmail, Content, PostedAt, IsApproved)
VALUES (@ArticleId, @AuthorName, @AuthorEmail, @Content, @PostedAt, 0);
SELECT CAST(SCOPE_IDENTITY() AS INT);";

            using (var conn = DbConnectionFactory.Create())
            using (var cmd = new SqlCommand(sql, conn))
            {
                var now = DateTime.UtcNow;
                cmd.Parameters.AddWithValue("@ArticleId",   comment.ArticleId);
                cmd.Parameters.AddWithValue("@AuthorName",  (object)comment.AuthorName  ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@AuthorEmail", (object)comment.AuthorEmail ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@Content",     (object)comment.Content     ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@PostedAt",    now);
                conn.Open();
                comment.Id         = (int)cmd.ExecuteScalar();
                comment.PostedAt   = now;
                comment.IsApproved = false;
            }
            return comment;
        }

        public bool Delete(int id)
        {
            using (var conn = DbConnectionFactory.Create())
            using (var cmd = new SqlCommand("DELETE FROM Comments WHERE Id = @Id", conn))
            {
                cmd.Parameters.AddWithValue("@Id", id);
                conn.Open();
                return cmd.ExecuteNonQuery() > 0;
            }
        }

        public bool Approve(int id)
        {
            using (var conn = DbConnectionFactory.Create())
            using (var cmd = new SqlCommand(
                "UPDATE Comments SET IsApproved = 1 WHERE Id = @Id", conn))
            {
                cmd.Parameters.AddWithValue("@Id", id);
                conn.Open();
                return cmd.ExecuteNonQuery() > 0;
            }
        }

        private static Comment Map(SqlDataReader r) => new Comment
        {
            Id          = r.GetInt32(r.GetOrdinal("Id")),
            ArticleId   = r.GetInt32(r.GetOrdinal("ArticleId")),
            AuthorName  = r["AuthorName"]  as string,
            AuthorEmail = r["AuthorEmail"] as string,
            Content     = r["Content"]     as string,
            PostedAt    = r.GetDateTime(r.GetOrdinal("PostedAt")),
            IsApproved  = r.GetBoolean(r.GetOrdinal("IsApproved"))
        };
    }
}
