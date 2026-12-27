using System.Web.Mvc;

namespace Sistema_de_Gestión_Ferreteria_Juanito.Models
{
    /// <summary>Los dos roles que crea el script de la base, con sus mismos números.</summary>
    public static class Rol
    {
        public const int Administrador = 1;
        public const int Cliente = 2;

        /// <summary>Para el formulario de usuarios. El cliente va primero: es el caso común.</summary>
        public static SelectListItem[] Opciones
        {
            get
            {
                return new[]
                {
                    new SelectListItem { Value = Cliente.ToString(), Text = "Cliente" },
                    new SelectListItem { Value = Administrador.ToString(), Text = "Administrador" }
                };
            }
        }

        public static string Nombre(int id)
        {
            return id == Administrador ? "Administrador" : "Cliente";
        }
    }
}
