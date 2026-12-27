using System.Data.Entity.Infrastructure;
using System.Net;
using System.Web.Http;
using ApiGestion.Models;

namespace ApiGestion.Controllers
{
    /// <summary>Conexión a la base y respuestas que comparten los controladores.</summary>
    public abstract class ControladorBase : ApiController
    {
        protected readonly BDGestionFJ db = new BDGestionFJ();

        /// <summary>409 con el motivo, para que la tienda pueda mostrarlo.</summary>
        protected IHttpActionResult Conflicto(string mensaje)
        {
            return Content(HttpStatusCode.Conflict, new HttpError(mensaje));
        }

        /// <summary>
        /// Elimina un registro. Si otros dependen de él, la base lo impide y se responde
        /// con <paramref name="siEstaEnUso"/> en vez de un error 500.
        /// </summary>
        protected IHttpActionResult Eliminar<T>(int id, string siEstaEnUso) where T : class
        {
            var registro = db.Set<T>().Find(id);
            if (registro == null)
            {
                return NotFound();
            }

            db.Set<T>().Remove(registro);
            try
            {
                db.SaveChanges();
            }
            catch (DbUpdateException)
            {
                return Conflicto(siEstaEnUso);
            }

            return StatusCode(HttpStatusCode.NoContent);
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
