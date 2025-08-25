using Microsoft.Owin;
using Owin;

[assembly: OwinStartupAttribute(typeof(PL_Producto.Startup))]
namespace PL_Producto
{
    public partial class Startup
    {
        public void Configuration(IAppBuilder app)
        {
            ConfigureAuth(app);
        }
    }
}
