using System.Web;
using System.Web.Mvc;
using System.Web.Security;

namespace Sistema_de_Gestión_Ferreteria_Juanito.Seguridad
{
    /// <summary>
    /// Limita un controlador a un rol. Ocultar un enlace del menú no alcanza:
    /// cualquiera puede escribir la dirección.
    /// </summary>
    public class SoloRolAttribute : AuthorizeAttribute
    {
        private readonly string rol;

        public SoloRolAttribute(int idRol)
        {
            rol = idRol.ToString();
        }

        protected override bool AuthorizeCore(HttpContextBase contexto)
        {
            // La cookie dura más que la sesión del servidor, y sin sesión no se sabe quién es.
            return base.AuthorizeCore(contexto)
                && contexto.Session["UserId"] != null
                && contexto.User.Identity.Name == rol;
        }

        protected override void HandleUnauthorizedRequest(AuthorizationContext filtro)
        {
            var contexto = filtro.HttpContext;
            if (contexto.User.Identity.IsAuthenticated && contexto.Session["UserId"] != null)
            {
                filtro.Result = new RedirectResult("~/");
                return;
            }

            FormsAuthentication.SignOut();
            base.HandleUnauthorizedRequest(filtro);
        }
    }
}
