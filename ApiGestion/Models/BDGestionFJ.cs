using System;
using System.ComponentModel.DataAnnotations.Schema;
using System.Data.Entity;
using System.Linq;

namespace ApiGestion.Models
{
    public partial class BDGestionFJ : DbContext
    {
        public BDGestionFJ()
            : base("name=BDGestionFJ")
        {
            this.Configuration.ProxyCreationEnabled = false;
        }

        public virtual DbSet<Producto> Producto { get; set; }
        public virtual DbSet<Rol> Rol { get; set; }
        public virtual DbSet<Usuario> Usuario { get; set; }
        public virtual DbSet<Compra> Compra { get; set; }
        public virtual DbSet<CompraDetalle> CompraDetalle { get; set; }


        protected override void OnModelCreating(DbModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Producto>()
                .Property(e => e.Nombre)
                .IsUnicode(false);

            modelBuilder.Entity<Producto>()
                .Property(e => e.Descripcion)
                .IsUnicode(false);

            modelBuilder.Entity<Producto>()
                .Property(e => e.Precio)
                .HasPrecision(10, 2);

            modelBuilder.Entity<Producto>()
              .HasMany(e => e.CompraDetalle)
              .WithOptional(e => e.Producto)
              .HasForeignKey(e => e.IdProducto);

            modelBuilder.Entity<Rol>()
                .Property(e => e.Nombre)
                .IsUnicode(false);

            modelBuilder.Entity<Rol>()
                .HasMany(e => e.Usuario)
                .WithOptional(e => e.Rol)
                .HasForeignKey(e => e.IdRol);

            modelBuilder.Entity<Usuario>()
                .Property(e => e.Correo)
                .IsUnicode(false);

            modelBuilder.Entity<Usuario>()
                .Property(e => e.Nombre)
                .IsUnicode(false);

            modelBuilder.Entity<Usuario>()
                .Property(e => e.Apellido)
                .IsUnicode(false);

            modelBuilder.Entity<Usuario>()
                .Property(e => e.Clave)
                .IsUnicode(false);

            modelBuilder.Entity<Usuario>()
             .HasMany(e => e.Compra)
             .WithOptional(e => e.Usuario)
             .HasForeignKey(e => e.IdUsuario);

            modelBuilder.Entity<Compra>()
               .Property(e => e.NumProductos);

            modelBuilder.Entity<Compra>()
               .Property(e => e.TipoPago)
               .IsUnicode(false);

            modelBuilder.Entity<Compra>()
              .Property(e => e.Total)
              .HasPrecision(10, 2);

            modelBuilder.Entity<Compra>()
              .HasMany(e => e.CompraDetalle)
              .WithOptional(e => e.Compra)
              .HasForeignKey(e => e.IdCompra);

            modelBuilder.Entity<CompraDetalle>()
              .Property(e => e.Cantidad);

            modelBuilder.Entity<CompraDetalle>()
               .Property(e => e.SubTotal)
               .HasPrecision(10, 2);

        }
    }
}
