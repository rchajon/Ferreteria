using System.ComponentModel.DataAnnotations;

namespace ApiGestion.Models
{
    /// <summary>Lo que se recibe para crear o cambiar un usuario.</summary>
    public class DatosDeUsuario
    {
        [Required]
        [StringLength(150)]
        public string Correo { get; set; }

        [Required]
        [StringLength(150)]
        public string Nombre { get; set; }

        [Required]
        [StringLength(150)]
        public string Apellido { get; set; }

        [StringLength(100, MinimumLength = 8, ErrorMessage = "La clave debe tener al menos 8 caracteres.")]
        public string Clave { get; set; }

        public int IdRol { get; set; }
    }

    /// <summary>Lo que se devuelve de un usuario: todo menos la clave.</summary>
    public class UsuarioPublico
    {
        public UsuarioPublico(Usuario usuario)
        {
            Id = usuario.Id;
            Correo = usuario.Correo;
            Nombre = usuario.Nombre;
            Apellido = usuario.Apellido;
            IdRol = usuario.IdRol;
        }

        public int Id { get; }
        public string Correo { get; }
        public string Nombre { get; }
        public string Apellido { get; }
        public int? IdRol { get; }
    }

    public class Credenciales
    {
        [Required]
        public string Correo { get; set; }

        [Required]
        public string Clave { get; set; }
    }
}
