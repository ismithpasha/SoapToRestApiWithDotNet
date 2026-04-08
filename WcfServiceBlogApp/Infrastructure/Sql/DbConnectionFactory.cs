using System.Configuration;
using System.Data.SqlClient;

namespace WcfServiceBlogApp.Infrastructure.Sql
{
    public static class DbConnectionFactory
    {
        private static readonly string ConnectionString =
            ConfigurationManager.ConnectionStrings["BlogDb"].ConnectionString;

        public static SqlConnection Create() => new SqlConnection(ConnectionString);
    }
}
