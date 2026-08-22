using System.Web.Http;
using Owin;

namespace Modern.WebApi
{
    /// <summary>OWIN self-hosted Web API 2 (net48, SDK-style csproj, PackageReference - no System.Web/IIS needed).</summary>
    public class Startup
    {
        public void Configuration(IAppBuilder appBuilder)
        {
            var config = new HttpConfiguration();
            config.Routes.MapHttpRoute(
                name: "DefaultApi",
                routeTemplate: "api/{controller}/{id}",
                defaults: new { id = RouteParameter.Optional });
            appBuilder.UseWebApi(config);
        }
    }
}
