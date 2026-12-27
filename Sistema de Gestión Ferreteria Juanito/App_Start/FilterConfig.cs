using System.Web;
using System.Web.Mvc;

namespace Sistema_de_Gestión_Ferreteria_Juanito
{
    public class FilterConfig
    {
        public static void RegisterGlobalFilters(GlobalFilterCollection filters)
        {
            filters.Add(new HandleErrorAttribute());

            // Todas las pantallas piden iniciar sesión, salvo las que llevan [AllowAnonymous].
            filters.Add(new AuthorizeAttribute());
        }
    }
}
