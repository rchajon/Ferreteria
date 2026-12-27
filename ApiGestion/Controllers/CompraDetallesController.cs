using System.Linq;
using ApiGestion.Models;

namespace ApiGestion.Controllers
{
    /// <summary>Solo consulta: el detalle se guarda junto con su compra.</summary>
    public class CompraDetallesController : ControladorBase
    {
        // GET: api/CompraDetalles?idCompra=5
        public IQueryable<CompraDetalle> GetCompraDetalles(int idCompra)
        {
            return db.CompraDetalle.Where(d => d.IdCompra == idCompra);
        }
    }
}
