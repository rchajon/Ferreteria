using System.Net.Http;
using System.Threading.Tasks;
using System.Web.Mvc;
using System.Web.Security;
using Serilog;
using Sistema_de_Gestión_Ferreteria_Juanito.Models;
using Sistema_de_Gestión_Ferreteria_Juanito.Servicios;

namespace Sistema_de_Gestión_Ferreteria_Juanito.Controllers
{
    [AllowAnonymous]
    public class CuentaController : Controller
    {
        // GET: Cuenta/Login
        public ActionResult Login()
        {
            return View();
        }

        // POST: Cuenta/Login
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> Login(string correo, string clave)
        {
            Usuario usuario;
            try
            {
                usuario = await ClienteApi.Consultar<Usuario>("Usuarios/Login", new { Correo = correo, Clave = clave });
            }
            catch (HttpRequestException ex)
            {
                Log.Error(ex, "No se pudo consultar la API al iniciar sesión");
                ViewBag.Message = "No se pudo conectar con el servicio. Intenta de nuevo.";
                return View();
            }

            if (usuario == null)
            {
                Log.Warning("Intento de inicio de sesión fallido");
                ViewBag.Message = "El correo o la clave no son correctos.";
                return View();
            }

            Session["UserId"] = usuario.Id;
            Session["UserNombre"] = usuario.Nombre + " " + usuario.Apellido;
            FormsAuthentication.SetAuthCookie(usuario.IdRol.ToString(), false);
            Log.Information("El usuario {IdUsuario} inició sesión", usuario.Id);

            return RedirectToAction("Index", "Home");
        }

        // GET: Cuenta/Logout
        public ActionResult Logout()
        {
            Session.Clear();
            FormsAuthentication.SignOut();
            return RedirectToAction("Login");
        }
    }
}
