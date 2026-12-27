using System.Linq;
using ApiGestion.Models;

namespace ApiGestion.Controllers
{
    /// <summary>Solo consulta: la aplicación depende de los dos roles que crea el script de la base.</summary>
    public class RolsController : ControladorBase
    {
        // GET: api/Rols
        public IQueryable<Rol> GetRoles()
        {
            return db.Rol.OrderBy(r => r.Id);
        }
    }
}
