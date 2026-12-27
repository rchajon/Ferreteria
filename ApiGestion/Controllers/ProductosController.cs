using System.Data.Entity.Infrastructure;
using System.Linq;
using System.Net;
using System.Web.Http;
using System.Web.Http.Description;
using ApiGestion.Models;

namespace ApiGestion.Controllers
{
    public class ProductosController : ControladorBase
    {
        // GET: api/Productos
        public IQueryable<Producto> GetProductos()
        {
            return db.Producto.OrderBy(p => p.Nombre);
        }

        // GET: api/Productos/5
        [ResponseType(typeof(Producto))]
        public IHttpActionResult GetProducto(int id)
        {
            var producto = db.Producto.Find(id);
            if (producto == null)
            {
                return NotFound();
            }

            return Ok(producto);
        }

        // PUT: api/Productos/5
        [ResponseType(typeof(void))]
        public IHttpActionResult PutProducto(int id, Producto producto)
        {
            if (producto == null || id != producto.Id)
            {
                return BadRequest("El producto no coincide.");
            }
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            // Se cargan los valores actuales para que EF compare la existencia contra la de la base.
            var actual = db.Producto.Find(id);
            if (actual == null)
            {
                return NotFound();
            }

            actual.Nombre = producto.Nombre;
            actual.Descripcion = producto.Descripcion;
            actual.Precio = producto.Precio;
            actual.Stock = producto.Stock;

            try
            {
                db.SaveChanges();
            }
            catch (DbUpdateConcurrencyException)
            {
                return Conflicto("La existencia cambió mientras editabas. Vuelve a abrir el producto.");
            }

            return StatusCode(HttpStatusCode.NoContent);
        }

        // POST: api/Productos
        [ResponseType(typeof(Producto))]
        public IHttpActionResult PostProducto(Producto producto)
        {
            if (producto == null || !ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            db.Producto.Add(producto);
            db.SaveChanges();

            return CreatedAtRoute("DefaultApi", new { id = producto.Id }, producto);
        }

        // DELETE: api/Productos/5
        [ResponseType(typeof(void))]
        public IHttpActionResult DeleteProducto(int id)
        {
            return Eliminar<Producto>(id, "Este producto ya tiene ventas. Pon su existencia en cero para dejar de venderlo.");
        }
    }
}
