using System;
using System.Web;
using WcfServiceBlogApp.Infrastructure.Sql;

namespace WcfServiceBlogApp
{
    public class Global : HttpApplication
    {
        protected void Application_Start(object sender, EventArgs e)
        {
            DatabaseInitializer.Initialize();
        }
    }
}
