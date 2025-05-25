using Newtonsoft.Json;
using Serilog;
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
    public class ProductoController : Controller
    {
        private static readonly HttpClient client = new HttpClient
        { 
            BaseAddress = new Uri(ConfigurationManager.AppSettings["UrlApiGestion"]),
            Timeout = TimeSpan.FromSeconds(30)
        };

        // GET: Product
        public ActionResult Index()
        {
            Producto model = new Producto();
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

        // GET: Producto/Create
        public ActionResult Create()
        {
            return View();
        }

        // POST: Producto/Create
        [HttpPost]
        public ActionResult Create(Producto newProducto)
        {
            try
            {
                if (ModelState.IsValid)
                {
                    bool creado = CreateProducto(newProducto);
                    if (creado)
                    {
                        return RedirectToAction("Index");
                    }
                    else
                    {
                        ModelState.AddModelError("", "Error al crear el Producto.");
                    }
                }
                return View(newProducto);

            }
            catch (Exception ex)
            {

                Log.Error(ex, "Ha ocurrido un error");
                return View("Error", ex);
            }

           
        }

        private bool CreateProducto(Producto newProducto)
        {
            string url = $"Productos";

            try
            {
                string jsonContent = JsonConvert.SerializeObject(newProducto);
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

        // GET: Producto/Edit/5
        public ActionResult Edit(int id)
        {
            Producto Producto = GetProductoById(id);
            if (Producto == null)
            {
                return HttpNotFound();
            }
            return View(Producto);
        }

        // Método para manejar la actualización del Producto
        [HttpPost]
        public ActionResult Edit(Producto updatedProducto)
        {
            if (ModelState.IsValid)
            {
                bool actualizado = ActualizarProducto(updatedProducto);
                if (actualizado)
                {
                    return RedirectToAction("Index");
                }
                else
                {
                    ModelState.AddModelError("", "Error al actualizar el Producto.");
                }
            }
            return View(updatedProducto);
        }

        private bool ActualizarProducto(Producto updatedProducto)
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
                Log.Error(ex, "Ha ocurrido un error");
                return false;
            }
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
                    Log.Error("Ha ocurrido un error al obtener producto");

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
            Producto Producto = GetProductoById(id);
            if (Producto == null)
            {
                return HttpNotFound();
            }
            return View(Producto);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(int id)
        {
            string url = $"Productos/{id}";

            HttpResponseMessage response = client.DeleteAsync(url).GetAwaiter().GetResult();
            if (response.IsSuccessStatusCode)
            {
                TempData["Mensaje"] = "Producto eliminado correctamente.";
            }
            else
            {
                TempData["Mensaje"] = "Error al eliminar el Producto.";
            }

            return RedirectToAction(nameof(Index));
        }
    }
}
