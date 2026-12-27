using System.ComponentModel.DataAnnotations;

namespace Sistema_de_Gestión_Ferreteria_Juanito.Models
{
    public class Producto
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Escribe el nombre.")]
        [StringLength(100)]
        public string Nombre { get; set; }

        [Required(ErrorMessage = "Escribe la descripción.")]
        [StringLength(250)]
        [Display(Name = "Descripción")]
        public string Descripcion { get; set; }

        [Range(0.01, 99999999, ErrorMessage = "El precio debe ser mayor a cero.")]
        public decimal Precio { get; set; }

        [Range(0, int.MaxValue, ErrorMessage = "La existencia no puede ser negativa.")]
        [Display(Name = "Existencia")]
        public int Stock { get; set; }
    }
}
