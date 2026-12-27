using System.ComponentModel.DataAnnotations;

namespace ApiGestion.Models
{
    /// <summary>Lo que envía la tienda para comprar. El precio y el total los pone la API.</summary>
    public class NuevaCompra
    {
        [Required]
        public int? IdUsuario { get; set; }

        [Required(ErrorMessage = "Elige el tipo de pago.")]
        [StringLength(100)]
        public string TipoPago { get; set; }

        [Required(ErrorMessage = "La compra debe tener al menos un producto.")]
        [MinLength(1, ErrorMessage = "La compra debe tener al menos un producto.")]
        public LineaDeCompra[] Productos { get; set; }
    }

    public class LineaDeCompra
    {
        public int IdProducto { get; set; }

        [Range(1, 10000, ErrorMessage = "La cantidad debe ser mayor a cero.")]
        public int Cantidad { get; set; }
    }
}
