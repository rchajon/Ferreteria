using System.Collections.Generic;
using System.Threading.Tasks;
using System.Web.Mvc;
using Sistema_de_Gestión_Ferreteria_Juanito.Models;
using Sistema_de_Gestión_Ferreteria_Juanito.Seguridad;
using Sistema_de_Gestión_Ferreteria_Juanito.Servicios;

namespace Sistema_de_Gestión_Ferreteria_Juanito.Controllers
{
    [SoloRol(Rol.Administrador)]
    public class ProductoController : Controller
    {
        // GET: Producto
        public async Task<ActionResult> Index()
        {
            return View(await ClienteApi.Obtener<List<Producto>>("Productos"));
        }

        // GET: Producto/Create
        public ActionResult Create()
        {
            return View();
        }

        // POST: Producto/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> Create(Producto producto)
        {
            if (!ModelState.IsValid)
            {
                return View(producto);
            }

            return Terminar(await ClienteApi.Crear("Productos", producto), producto, "El producto se creó.");
        }

        // GET: Producto/Edit/5
        public async Task<ActionResult> Edit(int id)
        {
            return VerOError(await ClienteApi.Obtener<Producto>($"Productos/{id}"));
        }

        // POST: Producto/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> Edit(Producto producto)
        {
            if (!ModelState.IsValid)
            {
                return View(producto);
            }

            return Terminar(await ClienteApi.Actualizar($"Productos/{producto.Id}", producto), producto, "El producto se actualizó.");
        }

        // GET: Producto/Delete/5
        public async Task<ActionResult> Delete(int id)
        {
            return VerOError(await ClienteApi.Obtener<Producto>($"Productos/{id}"));
        }

        // POST: Producto/DeleteConfirmed/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> DeleteConfirmed(int id)
        {
            var resultado = await ClienteApi.Eliminar($"Productos/{id}");
            TempData[resultado.Error == null ? "Mensaje" : "Error"] = resultado.Error ?? "El producto se eliminó.";
            return RedirectToAction("Index");
        }

        private ActionResult VerOError(Producto producto)
        {
            return producto == null ? HttpNotFound() : (ActionResult)View(producto);
        }

        /// <summary>Vuelve al listado, o al formulario con el motivo si la API no aceptó los datos.</summary>
        private ActionResult Terminar(Resultado resultado, Producto producto, string mensaje)
        {
            if (resultado.Error != null)
            {
                ModelState.AddModelError("", resultado.Error);
                return View(producto);
            }

            TempData["Mensaje"] = mensaje;
            return RedirectToAction("Index");
        }
    }
}
