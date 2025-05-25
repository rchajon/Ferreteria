using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace Sistema_de_Gestión_Ferreteria_Juanito.Models
{
    public class Usuario
    {
        public int Id { get; set; }
        [Required]
        public string Correo { get; set; }
        [Required]
        public string Nombre { get; set; }
        [Required]
        public string Apellido { get; set; }
        [Required]
        public string Clave { get; set; }
        public int IdRol { get; set; }

        public List<Usuario> Usuarios { get; set; }
    }

    
}