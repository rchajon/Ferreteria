using System.ComponentModel.DataAnnotations;

namespace Sistema_de_Gestión_Ferreteria_Juanito.Models
{
    public class Usuario
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Escribe el correo.")]
        [StringLength(150)]
        public string Correo { get; set; }

        [Required(ErrorMessage = "Escribe el nombre.")]
        [StringLength(150)]
        public string Nombre { get; set; }

        [Required(ErrorMessage = "Escribe el apellido.")]
        [StringLength(150)]
        public string Apellido { get; set; }

        /// <summary>Solo viaja hacia la API, que la guarda cifrada y nunca la devuelve.</summary>
        [DataType(DataType.Password)]
        [StringLength(100, MinimumLength = 8, ErrorMessage = "La clave debe tener al menos 8 caracteres.")]
        public string Clave { get; set; }

        [Display(Name = "Rol")]
        public int IdRol { get; set; }
    }
}
