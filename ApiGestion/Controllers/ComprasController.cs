using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Net;
using System.Web.Http;
using System.Web.Http.Description;
using ApiGestion.Models;

namespace ApiGestion.Controllers
{
    public class ComprasController : ApiController
    {
        private BDGestionFJ db = new BDGestionFJ();

        // GET: api/Compras
        public IQueryable<Compra> GetCompra()
        {
            // Incluye detalles y productos para consultas completas
            return db.Compra.Include(c => c.CompraDetalle.Select(d => d.Producto));
        }

        // GET: api/Compras/5
        [ResponseType(typeof(Compra))]
        public IHttpActionResult GetCompra(int id)
        {
            var compra = db.Compra
                .Include(c => c.CompraDetalle.Select(d => d.Producto))
                .FirstOrDefault(c => c.Id == id);

            if (compra == null)
            {
                return NotFound();
            }

            return Ok(compra);
        }

        // POST: api/Compras
        [ResponseType(typeof(Compra))]
        public IHttpActionResult PostCompra(Compra compra)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            // Verificar si el usuario existe
            var existeUsuario = db.Usuario.Any(u => u.Id == compra.IdUsuario);
            if (!existeUsuario)
                return Conflict();

            if (compra.CompraDetalle == null || !compra.CompraDetalle.Any())
                return BadRequest("La compra debe contener al menos un producto.");

            // Validar stock para cada producto en los detalles
            foreach (var detalle in compra.CompraDetalle)
            {
                var producto = db.Producto.Find(detalle.IdProducto);
                if (producto == null)
                    return BadRequest($"Producto con ID {detalle.IdProducto} no encontrado.");

                if (producto.Stock < detalle.Cantidad)
                    return BadRequest($"No hay suficiente stock para el producto {producto.Nombre}.");
            }

            // Reducir stock de productos
            foreach (var detalle in compra.CompraDetalle)
            {
                var producto = db.Producto.Find(detalle.IdProducto);
                producto.Stock -= detalle.Cantidad;
                db.Entry(producto).State = EntityState.Modified;

                // Calcular subtotal para cada detalle
                detalle.SubTotal = detalle.Cantidad * producto.Precio;
            }

            // Calcular total y num productos
            compra.Total = compra.CompraDetalle.Sum(d => d.SubTotal);
            compra.NumProductos = compra.CompraDetalle.Sum(d => d.Cantidad);

            // Agregar compra con detalles
            db.Compra.Add(compra);
            db.SaveChanges();

            return CreatedAtRoute("DefaultApi", new { id = compra.Id }, compra);
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                db.Dispose();
            }
            base.Dispose(disposing);
        }
    }
}
