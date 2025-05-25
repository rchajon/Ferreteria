using Newtonsoft.Json;
using Sistema_de_Gestión_Ferreteria_Juanito.Models;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Web;
using System.Web.Mvc;

namespace Sistema_de_Gestión_Ferreteria_Juanito.Controllers
{
    public class CarritoController : Controller
    {
        private static readonly HttpClient client = new HttpClient
        {
            BaseAddress = new Uri(ConfigurationManager.AppSettings["UrlApiGestion"]),
            Timeout = TimeSpan.FromSeconds(30)
        };
        // GET: Compra
        public ActionResult Index()
        {
            Compra model = new Compra();
            model.Productos = GetProductos();
            return View(model);
        }

        public List<Producto> GetProductos()
        {

            string url = $"Productos";
            HttpResponseMessage response = client.GetAsync(url).Result;

            if (response.IsSuccessStatusCode)
            {
                string jsonContent = response.Content.ReadAsStringAsync().Result;
                List<Producto> Producto = JsonConvert.DeserializeObject<List<Producto>>(jsonContent);
                return Producto;
            }
            else
            {
                return null;
            }
        }

        // Acción para agregar un producto al carrito
        public ActionResult AgregarAlCarrito(int id)
        {
            var producto = GetProductoById(id);
            if (producto == null)
            {
                return HttpNotFound();
            }

            var carrito = ObtenerCarrito();
            var item = carrito.FirstOrDefault(i => i.Producto.Id == id);

            if (item == null)
            {
                carrito.Add(new CarritoItem { Producto = producto, CantidadProducto = 1 });
            }
            else
            {
                item.CantidadProducto++;
            }

            GuardarCarrito(carrito);
            return RedirectToAction("Carrito");
        }

        // Acción para mostrar el carrito
        public ActionResult Carrito()
        {
            var carrito = ObtenerCarrito();
            return View(carrito);
        }

        // Acción para realizar la compra
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Comprar(string nombreCliente, string tipoPago, int userId, decimal total)
        {
            var carrito = ObtenerCarrito();

            var compra = new Compra
            {
                NumProductos = carrito.Sum(u => u.CantidadProducto),
                TipoPago = tipoPago,
                Total = total,
                IdUsuario = userId
            };

          var creado =  CreateCompra(compra);
            if (creado)
            {
                var compraId = GetCompras().OrderByDescending(obj => obj.Id).FirstOrDefault()?.Id;

                if (compraId != null)
                {

                    foreach (var item in carrito)
                    {
                        var compraDetalle = new CompraDetalle
                        {
                            IdCompra = (int)compraId,
                            IdProducto = item.Producto.Id,
                            Cantidad = item.CantidadProducto,
                            SubTotal = item.Producto.Precio * item.CantidadProducto
                        };

                        var creadoDet = CreateCompraDetalle(compraDetalle);

                        var producto = GetProductoById(item.Producto.Id);
                        producto.Stock = producto.Stock - item.CantidadProducto;
                        var ActStock = ActualizarStockProducto(producto);
                        if (!ActStock) {
                            ModelState.AddModelError("", "Error al actualizar el stock del producto.");
                        }
                    }
                }
            }
            else
            {
                ModelState.AddModelError("", "Error al crear la compra.");
            }

            LimpiarCarrito();

            return RedirectToAction("CompraRealizada");
        }

        private bool CreateCompra(Compra newCompra)
        {
            string url = $"Compras";

            try
            {
                string jsonContent = JsonConvert.SerializeObject(newCompra);
                HttpContent content = new StringContent(jsonContent, Encoding.UTF8, "application/json");
                HttpResponseMessage response = client.PostAsync(url, content).Result;
                return response.IsSuccessStatusCode;
            }
            catch (Exception ex)
            {
                return false;
            }
        }

        private bool CreateCompraDetalle(CompraDetalle newCompraDetalle)
        {
            string url = $"CompraDetalles";

            try
            {
                string jsonContent = JsonConvert.SerializeObject(newCompraDetalle);
                HttpContent content = new StringContent(jsonContent, Encoding.UTF8, "application/json");
                HttpResponseMessage response = client.PostAsync(url, content).Result;
                return response.IsSuccessStatusCode;
            }
            catch (Exception ex)
            {
                return false;
            }
        }

        // Acción para mostrar la confirmación de compra
        public ActionResult CompraRealizada()
        {
            return View();
        }

        // Métodos auxiliares para manejar el carrito en sesión
        private List<CarritoItem> ObtenerCarrito()
        {
            var carrito = Session["Carrito"] as List<CarritoItem>;
            if (carrito == null)
            {
                carrito = new List<CarritoItem>();
                Session["Carrito"] = carrito;
            }
            return carrito;
        }

        private void GuardarCarrito(List<CarritoItem> carrito)
        {
            Session["Carrito"] = carrito;
        }

        private void LimpiarCarrito()
        {
            Session["Carrito"] = new List<CarritoItem>();
        }

        public Producto GetProductoById(int id)
        {
            string url = $"Productos/{id}";
            try
            {
                HttpResponseMessage response = client.GetAsync(url).Result;
                if (response.IsSuccessStatusCode)
                {
                    string jsonContent = response.Content.ReadAsStringAsync().Result;
                    return JsonConvert.DeserializeObject<Producto>(jsonContent);
                }
                else
                {
                    return null;
                }
            }
            catch (Exception ex)
            {
                return null;
            }
        }

        public List<Compra> GetCompras()
        {

            string url = $"Compras";
            HttpResponseMessage response = client.GetAsync(url).Result;

            if (response.IsSuccessStatusCode)
            {
                string jsonContent = response.Content.ReadAsStringAsync().Result;
                List<Compra> compras = JsonConvert.DeserializeObject<List<Compra>>(jsonContent);
                return compras;
            }
            else
            {
                return null;
            }
        }

        private bool ActualizarStockProducto(Producto updatedProducto)
        {
            string url = $"Productos/{updatedProducto.Id}";

            try
            {
                string jsonContent = JsonConvert.SerializeObject(updatedProducto);
                HttpContent content = new StringContent(jsonContent, Encoding.UTF8, "application/json");
                HttpResponseMessage response = client.PutAsync(url, content).Result;

                return response.IsSuccessStatusCode;
            }
            catch (Exception ex)
            {
                return false;
            }
        }

        public ActionResult Historico()
        {
            Compra model = new Compra();
            model.Compras = GetCompras().ToList().Where(x => x.IdUsuario == int.Parse(Session["UserId"].ToString())).OrderBy(x => x.Id).ToList();
            return View(model);
        }

       
    }
}
