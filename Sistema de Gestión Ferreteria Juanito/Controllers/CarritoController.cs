using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Web.Mvc;
using Sistema_de_Gestión_Ferreteria_Juanito.Models;
using Sistema_de_Gestión_Ferreteria_Juanito.Seguridad;
using Sistema_de_Gestión_Ferreteria_Juanito.Servicios;

namespace Sistema_de_Gestión_Ferreteria_Juanito.Controllers
{
    [SoloRol(Rol.Cliente)]
    public class CarritoController : Controller
    {
        // El carrito vive en la sesión del servidor.
        private List<CarritoItem> Items
        {
            get
            {
                var items = Session["Carrito"] as List<CarritoItem>;
                if (items == null)
                {
                    items = new List<CarritoItem>();
                    Session["Carrito"] = items;
                }
                return items;
            }
        }

        // GET: Carrito
        public async Task<ActionResult> Index()
        {
            return View(await ClienteApi.Obtener<List<Producto>>("Productos"));
        }

        // GET: Carrito/Carrito
        public ActionResult Carrito()
        {
            return View(Items);
        }

        // POST: Carrito/Agregar/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> Agregar(int id)
        {
            var producto = await ClienteApi.Obtener<Producto>($"Productos/{id}");
            if (producto == null)
            {
                return HttpNotFound();
            }

            var item = Items.FirstOrDefault(i => i.Producto.Id == id);
            if (item == null)
            {
                item = new CarritoItem();
                Items.Add(item);
            }

            item.Producto = producto;   // con el precio y la existencia de ahora
            if (item.CantidadProducto < producto.Stock)
            {
                item.CantidadProducto++;
            }
            else
            {
                TempData["Error"] = $"No hay más existencia de {producto.Nombre}.";
            }

            Items.RemoveAll(i => i.CantidadProducto == 0);
            return RedirectToAction("Carrito");
        }

        // POST: Carrito/Quitar/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Quitar(int id)
        {
            Items.RemoveAll(i => i.Producto.Id == id);
            return RedirectToAction("Carrito");
        }

        // POST: Carrito/Comprar
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> Comprar(string tipoPago)
        {
            if (!Items.Any())
            {
                return RedirectToAction("Index");
            }

            // Solo se envía qué y cuánto. El precio, el total y la existencia los revisa la API.
            var resultado = await ClienteApi.Crear("Compras", new
            {
                IdUsuario = (int)Session["UserId"],
                TipoPago = tipoPago,
                Productos = Items.Select(i => new { IdProducto = i.Producto.Id, Cantidad = i.CantidadProducto })
            });

            if (resultado.Error != null)
            {
                // El carrito se conserva para poder corregirlo.
                TempData["Error"] = resultado.Error;
                return RedirectToAction("Carrito");
            }

            Items.Clear();
            return RedirectToAction("CompraRealizada");
        }

        // GET: Carrito/CompraRealizada
        public ActionResult CompraRealizada()
        {
            return View();
        }

        // GET: Carrito/Historico
        public async Task<ActionResult> Historico()
        {
            return View(await ClienteApi.Obtener<List<Compra>>($"Compras?idUsuario={Session["UserId"]}"));
        }
    }
}
