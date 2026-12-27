using System.Data.Entity.Infrastructure;
using System.Linq;
using System.Web.Http;
using System.Web.Http.Description;
using ApiGestion.Models;

namespace ApiGestion.Controllers
{
    public class ComprasController : ControladorBase
    {
        // GET: api/Compras?idUsuario=5
        public IQueryable<Compra> GetCompras(int idUsuario)
        {
            return db.Compra.Where(c => c.IdUsuario == idUsuario).OrderByDescending(c => c.Id);
        }

        // GET: api/Compras/5
        [ResponseType(typeof(Compra))]
        public IHttpActionResult GetCompra(int id)
        {
            var compra = db.Compra.Find(id);
            if (compra == null)
            {
                return NotFound();
            }

            return Ok(compra);
        }

        // POST: api/Compras
        // Guarda la compra, su detalle y la nueva existencia en un solo SaveChanges: todo o nada.
        [ResponseType(typeof(Compra))]
        public IHttpActionResult PostCompra(NuevaCompra nueva)
        {
            if (nueva == null)
            {
                return BadRequest("Faltan los datos de la compra.");
            }
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            if (!db.Usuario.Any(u => u.Id == nueva.IdUsuario))
            {
                return BadRequest("El usuario no existe.");
            }

            var compra = new Compra { IdUsuario = nueva.IdUsuario, TipoPago = nueva.TipoPago };

            // Un producto repetido se suma antes de compararlo con la existencia.
            foreach (var linea in nueva.Productos.GroupBy(p => p.IdProducto))
            {
                var cantidad = linea.Sum(p => p.Cantidad);
                var producto = db.Producto.Find(linea.Key);

                if (producto == null)
                {
                    return Conflicto("Uno de los productos ya no está disponible.");
                }
                if (producto.Stock < cantidad)
                {
                    return Conflicto($"No hay suficiente existencia de {producto.Nombre}. Quedan {producto.Stock}.");
                }

                producto.Stock -= cantidad;
                compra.CompraDetalle.Add(new CompraDetalle
                {
                    IdProducto = producto.Id,
                    Cantidad = cantidad,
                    SubTotal = producto.Precio * cantidad
                });
            }

            compra.NumProductos = compra.CompraDetalle.Sum(d => d.Cantidad);
            compra.Total = compra.CompraDetalle.Sum(d => d.SubTotal);
            db.Compra.Add(compra);

            try
            {
                db.SaveChanges();
            }
            catch (DbUpdateConcurrencyException)
            {
                // Producto.Stock lleva [ConcurrencyCheck]: si cambió desde que se leyó, no se guarda nada.
                return Conflicto("Alguien compró uno de estos productos al mismo tiempo. Intenta de nuevo.");
            }

            return CreatedAtRoute("DefaultApi", new { id = compra.Id }, compra);
        }
    }
}
