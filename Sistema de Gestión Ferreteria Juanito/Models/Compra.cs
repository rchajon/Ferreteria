namespace Sistema_de_Gestión_Ferreteria_Juanito.Models
{
    public class Compra
    {
        public int Id { get; set; }
        public int NumProductos { get; set; }
        public string TipoPago { get; set; }
        public decimal Total { get; set; }
    }

    /// <summary>Un producto dentro del carrito.</summary>
    public class CarritoItem
    {
        public Producto Producto { get; set; }
        public int CantidadProducto { get; set; }

        public decimal SubTotal
        {
            get { return Producto.Precio * CantidadProducto; }
        }
    }
}
