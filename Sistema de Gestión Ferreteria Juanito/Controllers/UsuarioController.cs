using Newtonsoft.Json;
using Serilog;
using Sistema_de_Gestión_Ferreteria_Juanito.Models;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Net.Http;
using System.Security.Claims;
using System.Text;
using System.Web;
using System.Web.Mvc;
using System.Web.Security;

namespace Sistema_de_Gestión_Ferreteria_Juanito.Controllers
{
    public class UsuarioController : Controller
    {

        private static readonly HttpClient client = new HttpClient
        {
            BaseAddress = new Uri(ConfigurationManager.AppSettings["UrlApiGestion"]),
            Timeout = TimeSpan.FromSeconds(30)
        };
        // GET: Usuario

        [Authorize]
        public ActionResult Index()
        {
            Usuario model = new Usuario();
            model.Usuarios = GetUsuarios();
            
            return View(model);
        }

        public List<Usuario> GetUsuarios()
        {

            string url = $"Usuarios";
            HttpResponseMessage response = client.GetAsync(url).Result;

            if (response.IsSuccessStatusCode)
            {
                string jsonContent = response.Content.ReadAsStringAsync().Result;
                List<Usuario> usuario = JsonConvert.DeserializeObject<List<Usuario>>(jsonContent);
                return usuario;
            }
            else
            {
                return null;
            }
        }

        // GET: Usuario/Create
        public ActionResult Create()
        {
            return View();
        }

        // POST: Usuario/Create
        [HttpPost]
        public ActionResult Create(Usuario newUsuario)
        {
            if (ModelState.IsValid)
            {
                bool creado = CreateUsuario(newUsuario);
                if (creado)
                {
                    return RedirectToAction("Index"); 
                }
                else
                {
                    ModelState.AddModelError("", "Error al crear el usuario.");
                }
            }
            return View(newUsuario);
        }

        private bool CreateUsuario(Usuario newUsuario)
        {
            string url = $"Usuarios";

            try
            {
                string jsonContent = JsonConvert.SerializeObject(newUsuario);
                HttpContent content = new StringContent(jsonContent, Encoding.UTF8, "application/json");
                HttpResponseMessage response = client.PostAsync(url, content).Result;
                return response.IsSuccessStatusCode;
            }
            catch (Exception ex)
            {
                Log.Error(ex, "Ha ocurrido un error");
                return false;
            }
        }

        // GET: Usuario/Edit/5
        public ActionResult Edit(int id)
        {
            Usuario usuario = GetUsuarioById(id);
            if (usuario == null)
            {
                return HttpNotFound();
            }
            return View(usuario);
        }

        // Método para manejar la actualización del usuario
        [HttpPost]
        public ActionResult Edit(Usuario updatedUsuario)
        {
            if (ModelState.IsValid)
            {
                bool actualizado = ActualizarUsuario(updatedUsuario);
                if (actualizado)
                {
                    return RedirectToAction("Index");
                }
                else
                {
                    ModelState.AddModelError("", "Error al actualizar el usuario.");
                }
            }
            return View(updatedUsuario);
        }

        private bool ActualizarUsuario(Usuario updatedUsuario)
        {
            string url = $"Usuarios/{updatedUsuario.Id}";

            try
            {
                string jsonContent = JsonConvert.SerializeObject(updatedUsuario);
                HttpContent content = new StringContent(jsonContent, Encoding.UTF8, "application/json");
                HttpResponseMessage response = client.PutAsync(url, content).Result;
                
                return response.IsSuccessStatusCode;
            }
            catch (Exception ex)
            {
                Log.Error(ex, "Ha ocurrido un error");
                return false;
            }
        }
        public Usuario GetUsuarioById(int id)
        {
            string url = $"Usuarios/{id}";
            try
            {
                HttpResponseMessage response = client.GetAsync(url).Result;
                if (response.IsSuccessStatusCode)
                {
                    string jsonContent = response.Content.ReadAsStringAsync().Result;
                    return JsonConvert.DeserializeObject<Usuario>(jsonContent);
                }
                else
                {
                    Log.Error("Ha ocurrido un error al obtener usuario");

                    return null;
                }
            }
            catch (Exception ex)
            {
                Log.Error(ex, "Ha ocurrido un error");
                return null;
            }
        }

       //GET Delete
        public ActionResult Delete(int id)
        {
            Usuario usuario = GetUsuarioById(id);
            if (usuario == null)
            {
                return HttpNotFound();
            }
            return View(usuario);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(int id)
        {
            string url = $"Usuarios/{id}";

            HttpResponseMessage response = client.DeleteAsync(url).GetAwaiter().GetResult();
            if (response.IsSuccessStatusCode)
            {
                TempData["Mensaje"] = "Usuario eliminado correctamente.";
            }
            else
            {
                TempData["Mensaje"] = "Error al eliminar el usuario.";
            }

            return RedirectToAction(nameof(Index));
        }
    }
}
