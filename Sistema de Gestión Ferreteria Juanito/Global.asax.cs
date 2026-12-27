using Serilog;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.Web.Optimization;
using System.Web.Routing;

namespace Sistema_de_Gestión_Ferreteria_Juanito
{
    public class MvcApplication : System.Web.HttpApplication
    {
        protected void Application_Start()
        {
            // Con una ruta relativa, IIS Express escribiría en su propia carpeta y no en la del proyecto.
            Log.Logger = new LoggerConfiguration()
                .WriteTo.File(Server.MapPath("~/logs/log.txt"), rollingInterval: RollingInterval.Day)
                .CreateLogger();

            Log.Information("La aplicación inició");

            AreaRegistration.RegisterAllAreas();
            FilterConfig.RegisterGlobalFilters(GlobalFilters.Filters);
            RouteConfig.RegisterRoutes(RouteTable.Routes);
            BundleConfig.RegisterBundles(BundleTable.Bundles);
        }

        protected void Application_Error()
        {
            var exception = Server.GetLastError();
            Log.Error(exception, "Se produjo una excepción no controlada");
        }

        protected void Application_End()
        {
            Log.Information("La aplicación se detuvo");
            Log.CloseAndFlush();
        }
    }
}
