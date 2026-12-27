using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Web.Helpers;
using System.Web.Http;
using System.Web.Http.Description;
using ApiGestion.Models;

namespace ApiGestion.Controllers
{
    /// <summary>
    /// Las claves se guardan con Crypto.HashPassword (PBKDF2 con sal) y nunca salen de la API:
    /// las respuestas usan <see cref="UsuarioPublico"/>, que no tiene ese dato.
    /// </summary>
    public class UsuariosController : ControladorBase
    {
        // Hash de una clave al azar. Se compara también cuando el correo no existe,
        // para que el tiempo de respuesta no delate qué correos tienen cuenta.
        private static readonly string HashDeRelleno = Crypto.HashPassword(Crypto.GenerateSalt());

        // GET: api/Usuarios
        public IEnumerable<UsuarioPublico> GetUsuarios()
        {
            return db.Usuario.OrderBy(u => u.Nombre).ToList().Select(u => new UsuarioPublico(u));
        }

        // GET: api/Usuarios/5
        [ResponseType(typeof(UsuarioPublico))]
        public IHttpActionResult GetUsuario(int id)
        {
            var usuario = db.Usuario.Find(id);
            if (usuario == null)
            {
                return NotFound();
            }

            return Ok(new UsuarioPublico(usuario));
        }

        // POST: api/Usuarios/Login
        // Por POST: en una dirección, la clave quedaría en los registros del servidor.
        [HttpPost]
        [Route("api/Usuarios/Login")]
        [ResponseType(typeof(UsuarioPublico))]
        public IHttpActionResult Login(Credenciales credenciales)
        {
            if (credenciales == null || !ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var usuario = db.Usuario.FirstOrDefault(u => u.Correo == credenciales.Correo);
            var correcta = Crypto.VerifyHashedPassword(usuario?.Clave ?? HashDeRelleno, credenciales.Clave);
            if (usuario == null || !correcta)
            {
                return NotFound();
            }

            return Ok(new UsuarioPublico(usuario));
        }

        // POST: api/Usuarios
        [ResponseType(typeof(UsuarioPublico))]
        public IHttpActionResult PostUsuario(DatosDeUsuario datos)
        {
            if (datos != null && string.IsNullOrEmpty(datos.Clave))
            {
                ModelState.AddModelError("Clave", "La clave es obligatoria.");
            }
            if (datos == null || !ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var problema = Revisar(datos, 0);
            if (problema != null)
            {
                return Conflicto(problema);
            }

            var usuario = new Usuario();
            Copiar(datos, usuario);
            db.Usuario.Add(usuario);
            db.SaveChanges();

            return CreatedAtRoute("DefaultApi", new { id = usuario.Id }, new UsuarioPublico(usuario));
        }

        // PUT: api/Usuarios/5
        // Sin clave, conserva la que ya tenía.
        [ResponseType(typeof(void))]
        public IHttpActionResult PutUsuario(int id, DatosDeUsuario datos)
        {
            if (datos == null || !ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var usuario = db.Usuario.Find(id);
            if (usuario == null)
            {
                return NotFound();
            }

            var problema = Revisar(datos, id);
            if (problema != null)
            {
                return Conflicto(problema);
            }

            Copiar(datos, usuario);
            db.SaveChanges();

            return StatusCode(HttpStatusCode.NoContent);
        }

        // DELETE: api/Usuarios/5
        [ResponseType(typeof(void))]
        public IHttpActionResult DeleteUsuario(int id)
        {
            return Eliminar<Usuario>(id, "Este usuario tiene compras registradas y no se puede eliminar.");
        }

        private string Revisar(DatosDeUsuario datos, int id)
        {
            if (db.Usuario.Any(u => u.Correo == datos.Correo && u.Id != id))
            {
                return "Ya existe un usuario con ese correo.";
            }
            if (!db.Rol.Any(r => r.Id == datos.IdRol))
            {
                return "El rol no existe.";
            }
            return null;
        }

        private static void Copiar(DatosDeUsuario datos, Usuario usuario)
        {
            usuario.Correo = datos.Correo;
            usuario.Nombre = datos.Nombre;
            usuario.Apellido = datos.Apellido;
            usuario.IdRol = datos.IdRol;
            if (!string.IsNullOrEmpty(datos.Clave))
            {
                usuario.Clave = Crypto.HashPassword(datos.Clave);
            }
        }
    }
}
