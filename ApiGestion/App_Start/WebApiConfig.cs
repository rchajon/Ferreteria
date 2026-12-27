using System.Configuration;
using System.Web.Http;
using ApiGestion.Seguridad;

namespace ApiGestion
{
    public static class WebApiConfig
    {
        public static void Register(HttpConfiguration config)
        {
            config.MessageHandlers.Add(new LlaveHandler(ConfigurationManager.AppSettings["LlaveApi"]));

            config.MapHttpAttributeRoutes();

            config.Routes.MapHttpRoute(
                name: "DefaultApi",
                routeTemplate: "api/{controller}/{id}",
                defaults: new { id = RouteParameter.Optional }
            );
        }
    }
}
