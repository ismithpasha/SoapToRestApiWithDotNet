using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using WcfServiceBlogApp.Domain.Entities;
using WcfServiceBlogApp.Domain.Repositories;

namespace WcfServiceBlogApp.Infrastructure.Sql
{
    public class SqlAuthorRepository : IAuthorRepository
    {
        public IEnumerable<Author> GetAll()
        {
            var list = new List<Author>();
            using (var conn = DbConnectionFactory.Create())
            using (var cmd = new SqlCommand(
                "SELECT * FROM Authors ORDER BY JoinedAt DESC", conn))
            {
                conn.Open();
                using (var r = cmd.ExecuteReader())
                    while (r.Read()) list.Add(Map(r));
            }
            return list;
        }

        public Author GetById(int id)
        {
            using (var conn = DbConnectionFactory.Create())
            using (var cmd = new SqlCommand(
                "SELECT * FROM Authors WHERE Id = @Id", conn))
            {
                cmd.Parameters.AddWithValue("@Id", id);
                conn.Open();
                using (var r = cmd.ExecuteReader())
                    return r.Read() ? Map(r) : null;
            }
        }

        public Author GetByEmail(string email)
        {
            using (var conn = DbConnectionFactory.Create())
            using (var cmd = new SqlCommand(
                "SELECT * FROM Authors WHERE Email = @Email", conn))
            {
                cmd.Parameters.AddWithValue("@Email", email);
                conn.Open();
                using (var r = cmd.ExecuteReader())
                    return r.Read() ? Map(r) : null;
            }
        }

        public Author Add(Author author)
        {
            const string sql = @"
INSERT INTO Authors (FirstName, LastName, Email, Bio, JoinedAt)
VALUES (@FirstName, @LastName, @Email, @Bio, @JoinedAt);
SELECT CAST(SCOPE_IDENTITY() AS INT);";

            using (var conn = DbConnectionFactory.Create())
            using (var cmd = new SqlCommand(sql, conn))
            {
                var now = DateTime.UtcNow;
                cmd.Parameters.AddWithValue("@FirstName", (object)author.FirstName ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@LastName",  (object)author.LastName  ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@Email",     (object)author.Email     ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@Bio",       (object)author.Bio       ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@JoinedAt",  now);
                conn.Open();
                author.Id       = (int)cmd.ExecuteScalar();
                author.JoinedAt = now;
            }
            return author;
        }

        public bool Delete(int id)
        {
            using (var conn = DbConnectionFactory.Create())
            using (var cmd = new SqlCommand("DELETE FROM Authors WHERE Id = @Id", conn))
            {
                cmd.Parameters.AddWithValue("@Id", id);
                conn.Open();
                return cmd.ExecuteNonQuery() > 0;
            }
        }

        private static Author Map(SqlDataReader r) => new Author
        {
            Id        = r.GetInt32(r.GetOrdinal("Id")),
            FirstName = r["FirstName"] as string,
            LastName  = r["LastName"]  as string,
            Email     = r["Email"]     as string,
            Bio       = r["Bio"]       as string,
            JoinedAt  = r.GetDateTime(r.GetOrdinal("JoinedAt"))
        };
    }
}
