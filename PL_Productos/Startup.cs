using Microsoft.Owin;
using Owin;

[assembly: OwinStartupAttribute(typeof(PL_Productos.Startup))]
namespace PL_Productos
{
    public partial class Startup
    {
        public void Configuration(IAppBuilder app)
        {
            ConfigureAuth(app);
        }
    }
}
