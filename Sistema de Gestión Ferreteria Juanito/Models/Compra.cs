using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace Sistema_de_Gestión_Ferreteria_Juanito.Models
{
    public class Compra
    {
        public int Id { get; set; }
        public int NumProductos { get; set; }
        [Required]
        [StringLength(100)]
        public string TipoPago { get; set; }
        public decimal Total { get; set; }
        public int IdUsuario { get; set; }
        public List<CompraDetalle> compraDetalles { get; set; }
        public List<Compra> Compras { get; set; }
        public List<CarritoItem> Items { get; set; }
        public List<Producto> Productos { get; set; }

    }


    public class CompraDetalle
    {
        public int Id { get; set; }
        public int IdCompra { get; set; }
        public int IdProducto { get; set; }
        public int Cantidad { get; set; }
        public decimal SubTotal { get; set; }
    }

    public class CarritoItem
    {
        public Producto Producto { get; set; }
        public int CantidadProducto { get; set; }

    }
}