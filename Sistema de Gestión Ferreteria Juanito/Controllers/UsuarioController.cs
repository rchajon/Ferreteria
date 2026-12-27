using System.Collections.Generic;
using System.Threading.Tasks;
using System.Web.Mvc;
using Sistema_de_Gestión_Ferreteria_Juanito.Models;
using Sistema_de_Gestión_Ferreteria_Juanito.Seguridad;
using Sistema_de_Gestión_Ferreteria_Juanito.Servicios;

namespace Sistema_de_Gestión_Ferreteria_Juanito.Controllers
{
    [SoloRol(Rol.Administrador)]
    public class UsuarioController : Controller
    {
        // GET: Usuario
        public async Task<ActionResult> Index()
        {
            return View(await ClienteApi.Obtener<List<Usuario>>("Usuarios"));
        }

        // GET: Usuario/Create
        public ActionResult Create()
        {
            return View();
        }

        // POST: Usuario/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> Create(Usuario usuario)
        {
            if (string.IsNullOrEmpty(usuario.Clave))
            {
                ModelState.AddModelError("Clave", "Escribe la clave.");
            }
            if (!ModelState.IsValid)
            {
                return View(usuario);
            }

            return Terminar(await ClienteApi.Crear("Usuarios", usuario), usuario, "El usuario se creó.");
        }

        // GET: Usuario/Edit/5
        public async Task<ActionResult> Edit(int id)
        {
            return VerOError(await ClienteApi.Obtener<Usuario>($"Usuarios/{id}"));
        }

        // POST: Usuario/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> Edit(Usuario usuario)
        {
            if (!ModelState.IsValid)
            {
                return View(usuario);
            }

            return Terminar(await ClienteApi.Actualizar($"Usuarios/{usuario.Id}", usuario), usuario, "El usuario se actualizó.");
        }

        // GET: Usuario/Delete/5
        public async Task<ActionResult> Delete(int id)
        {
            return VerOError(await ClienteApi.Obtener<Usuario>($"Usuarios/{id}"));
        }

        // POST: Usuario/DeleteConfirmed/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> DeleteConfirmed(int id)
        {
            if (id == (int)Session["UserId"])
            {
                TempData["Error"] = "No puedes eliminar tu propia cuenta.";
                return RedirectToAction("Index");
            }

            var resultado = await ClienteApi.Eliminar($"Usuarios/{id}");
            TempData[resultado.Error == null ? "Mensaje" : "Error"] = resultado.Error ?? "El usuario se eliminó.";
            return RedirectToAction("Index");
        }

        private ActionResult VerOError(Usuario usuario)
        {
            return usuario == null ? HttpNotFound() : (ActionResult)View(usuario);
        }

        /// <summary>Vuelve al listado, o al formulario con el motivo si la API no aceptó los datos.</summary>
        private ActionResult Terminar(Resultado resultado, Usuario usuario, string mensaje)
        {
            if (resultado.Error != null)
            {
                ModelState.AddModelError("", resultado.Error);
                return View(usuario);
            }

            TempData["Mensaje"] = mensaje;
            return RedirectToAction("Index");
        }
    }
}
