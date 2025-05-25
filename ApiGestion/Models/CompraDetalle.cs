namespace ApiGestion.Models
{
    using Newtonsoft.Json;
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("CompraDetalle")]
    public partial class CompraDetalle
    {
        public int Id { get; set; }
        public int? IdCompra { get; set; }
        public int? IdProducto { get; set; }
        public int Cantidad { get; set; }
        public decimal SubTotal { get; set; }

        [JsonIgnore]
        public virtual Compra Compra { get; set; }

        [JsonIgnore]
        public virtual Producto Producto { get; set; }

    }
}