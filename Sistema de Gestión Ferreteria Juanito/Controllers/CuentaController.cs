using Newtonsoft.Json;
using Serilog;
using Sistema_de_Gestión_Ferreteria_Juanito.Models;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Net.Http;
using System.Threading.Tasks;
using System.Web;
using System.Web.Mvc;
using System.Web.Security;

namespace Sistema_de_Gestión_Ferreteria_Juanito.Controllers
{
    public class CuentaController : Controller
    {
        private static readonly HttpClient client = new HttpClient
        {
            BaseAddress = new Uri(ConfigurationManager.AppSettings["UrlApiGestion"]),
            Timeout = TimeSpan.FromSeconds(30)
        };

        // GET: Cuenta
        [HttpGet]
        public ActionResult Login()
        {
            return View();
        }

        [HttpPost]
        public ActionResult Login(string correo, string clave)
        {
            Usuario usuario = new Usuario();
            usuario = GetUsuario(correo, clave);

            if (usuario != null)
            {
                Session["UserId"] = usuario.Id;
                Session["UserNombre"] = usuario.Nombre + " " + usuario.Apellido;

                Log.Information("Usuario inicia el sistema correctamente");
                FormsAuthentication.SetAuthCookie(usuario.IdRol.ToString(), false);
                return RedirectToAction("Index", "Home");
            }

            ViewBag.Message = "Credenciales incorrectas";
            return View();
        }

        public Usuario GetUsuario(string correo, string clave)
        {

            string url = $"Usuarios?correo={correo}&clave={clave}";
            HttpResponseMessage response = client.GetAsync(url).Result;

            if (response.IsSuccessStatusCode)
            {
                string jsonContent = response.Content.ReadAsStringAsync().Result;
                Usuario usuario = JsonConvert.DeserializeObject<Usuario>(jsonContent);
                return usuario;
            }
            else
            {
                return null;
            }
        }

        public ActionResult Logout()
        {
            Session.Clear();
            FormsAuthentication.SignOut();
            return RedirectToAction("Login");
        }
    }
}