using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Entity;
using System.Data.Entity.Infrastructure;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Http;
using System.Web.Http.Description;
using ApiGestion.Models;

namespace ApiGestion.Controllers
{
    public class CompraDetallesController : ApiController
    {
        private BDGestionFJ db = new BDGestionFJ();

        // GET: api/CompraDetalles
        public IQueryable<CompraDetalle> GetCompraDetalle()
        {
            return db.CompraDetalle;
        }

        // GET: api/CompraDetalles/5
        [ResponseType(typeof(CompraDetalle))]
        public IHttpActionResult GetCompraDetalle(int id)
        {
            CompraDetalle compraDetalle = db.CompraDetalle.Find(id);
            if (compraDetalle == null)
            {
                return NotFound();
            }

            return Ok(compraDetalle);
        }

        // POST: api/CompraDetalles
        [ResponseType(typeof(CompraDetalle))]
        public IHttpActionResult PostCompraDetalle(CompraDetalle compraDetalle)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            //Verificar si la compra ya existe
            var existeCompra = db.Compra.Any(u => u.Id == compraDetalle.IdCompra);
            if (!existeCompra)
            {
                return Conflict();
            }

            //Verificar si el producto de la compra es correcto
            var existeProducto = db.Producto.Any(u => u.Id == compraDetalle.IdProducto);
            if (!existeProducto)
            {
                return Conflict();
            }

            db.CompraDetalle.Add(compraDetalle);
            db.SaveChanges();

            return CreatedAtRoute("DefaultApi", new { id = compraDetalle.Id }, compraDetalle);
        }

        private bool CompraDetalleExists(int id)
        {
            return db.CompraDetalle.Count(e => e.Id == id) > 0;
        }
    }
}