using Microsoft.Owin;
using Owin;

[assembly: OwinStartupAttribute(typeof(VistasSQL.Startup))]
namespace VistasSQL
{
    public partial class Startup
    {
        public void Configuration(IAppBuilder app)
        {
            ConfigureAuth(app);
        }
    }
}
