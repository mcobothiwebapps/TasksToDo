using Microsoft.Owin;
using Owin;

[assembly: OwinStartupAttribute(typeof(TasksToDo.Startup))]
namespace TasksToDo
{
    public partial class Startup
    {
        public void Configuration(IAppBuilder app)
        {
            ConfigureAuth(app);
        }
    }
}
