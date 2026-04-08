using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using WcfServiceBlogApp.Domain.Entities;
using WcfServiceBlogApp.Domain.Repositories;

namespace WcfServiceBlogApp.Infrastructure.Sql
{
    public class SqlCategoryRepository : ICategoryRepository
    {
        public IEnumerable<Category> GetAll()
        {
            var list = new List<Category>();
            using (var conn = DbConnectionFactory.Create())
            using (var cmd = new SqlCommand(
                "SELECT * FROM Categories ORDER BY Name", conn))
            {
                conn.Open();
                using (var r = cmd.ExecuteReader())
                    while (r.Read()) list.Add(Map(r));
            }
            return list;
        }

        public Category GetById(int id)
        {
            using (var conn = DbConnectionFactory.Create())
            using (var cmd = new SqlCommand(
                "SELECT * FROM Categories WHERE Id = @Id", conn))
            {
                cmd.Parameters.AddWithValue("@Id", id);
                conn.Open();
                using (var r = cmd.ExecuteReader())
                    return r.Read() ? Map(r) : null;
            }
        }

        public Category GetBySlug(string slug)
        {
            using (var conn = DbConnectionFactory.Create())
            using (var cmd = new SqlCommand(
                "SELECT * FROM Categories WHERE Slug = @Slug", conn))
            {
                cmd.Parameters.AddWithValue("@Slug", slug);
                conn.Open();
                using (var r = cmd.ExecuteReader())
                    return r.Read() ? Map(r) : null;
            }
        }

        public Category Add(Category category)
        {
            const string sql = @"
INSERT INTO Categories (Name, Description, Slug)
VALUES (@Name, @Description, @Slug);
SELECT CAST(SCOPE_IDENTITY() AS INT);";

            using (var conn = DbConnectionFactory.Create())
            using (var cmd = new SqlCommand(sql, conn))
            {
                cmd.Parameters.AddWithValue("@Name",        (object)category.Name        ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@Description", (object)category.Description ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@Slug",        (object)category.Slug        ?? DBNull.Value);
                conn.Open();
                category.Id = (int)cmd.ExecuteScalar();
            }
            return category;
        }

        public bool Delete(int id)
        {
            using (var conn = DbConnectionFactory.Create())
            using (var cmd = new SqlCommand("DELETE FROM Categories WHERE Id = @Id", conn))
            {
                cmd.Parameters.AddWithValue("@Id", id);
                conn.Open();
                return cmd.ExecuteNonQuery() > 0;
            }
        }

        private static Category Map(SqlDataReader r) => new Category
        {
            Id          = r.GetInt32(r.GetOrdinal("Id")),
            Name        = r["Name"]        as string,
            Description = r["Description"] as string,
            Slug        = r["Slug"]        as string
        };
    }
}
