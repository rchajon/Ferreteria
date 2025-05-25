namespace ApiGestion.Models
{
    using Newtonsoft.Json;
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("Compra")]
    public partial class Compra
    {
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2214:DoNotCallOverridableMethodsInConstructors")]
        public Compra()
        {
            CompraDetalle = new HashSet<CompraDetalle>();
        }
        public int Id { get; set; }
        public int NumProductos { get; set; }
        [Required]
        [StringLength(100)]
        public string TipoPago { get; set; }
        public decimal Total { get; set; }
        public int? IdUsuario { get; set; }

        [JsonIgnore]
        public virtual Usuario Usuario { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        [JsonIgnore]
        public virtual ICollection<CompraDetalle> CompraDetalle { get; set; }

    }
}