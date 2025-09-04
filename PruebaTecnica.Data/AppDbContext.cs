using Microsoft.EntityFrameworkCore;
using PruebaTecnica.Entities;

namespace PruebaTecnica.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<Cliente> Clientes { get; set; }
        public DbSet<Tienda> Tiendas { get; set; }
        public DbSet<Articulo> Articulos { get; set; }
        public DbSet<ClienteArticulo> ClienteArticulos { get; set; }
        public DbSet<ArticuloTienda> ArticuloTiendas { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Configurar entidad Cliente
            modelBuilder.Entity<Cliente>(entity =>
            {
                entity.HasKey(e => e.IdCliente);
                entity.Property(e => e.Nombre).IsRequired().HasMaxLength(500);
                entity.Property(e => e.Apellido).IsRequired().HasMaxLength(500);
                entity.Property(e => e.Direccion).HasMaxLength(500);
            });

            // Configurar entidad Tienda
            modelBuilder.Entity<Tienda>(entity =>
            {
                entity.HasKey(e => e.IdTienda);
                entity.Property(e => e.Sucursal).IsRequired().HasMaxLength(500);
                entity.Property(e => e.Direccion).HasMaxLength(500);
            });

            // Configurar entidad Articulo
            modelBuilder.Entity<Articulo>(entity =>
            {
                entity.HasKey(e => e.IdArticulo);
                entity.Property(e => e.Codigo).IsRequired().HasMaxLength(12);
                entity.Property(e => e.Descripcion).HasMaxLength(500);
                entity.Property(e => e.Precio).HasColumnType("decimal(18,2)");
                entity.Property(e => e.Imagen).HasMaxLength(255);

                // Índice único para el código
                entity.HasIndex(e => e.Codigo).IsUnique();
            });

            // Configurar entidad ClienteArticulo
            modelBuilder.Entity<ClienteArticulo>(entity =>
            {
                entity.HasKey(e => e.Id);

                entity.HasOne(d => d.Cliente)
                    .WithMany(p => p.ClienteArticulos)
                    .HasForeignKey(d => d.IdCliente)
                    .OnDelete(DeleteBehavior.ClientSetNull);

                entity.HasOne(d => d.Articulo)
                    .WithMany(p => p.ClienteArticulos)
                    .HasForeignKey(d => d.IdArticulo)
                    .OnDelete(DeleteBehavior.ClientSetNull);
            });

            // Configurar entidad ArticuloTienda
            modelBuilder.Entity<ArticuloTienda>(entity =>
            {
                entity.HasKey(e => e.Id);

                entity.HasOne(d => d.Articulo)
                    .WithMany(p => p.ArticuloTiendas)
                    .HasForeignKey(d => d.IdArticulo)
                    .OnDelete(DeleteBehavior.ClientSetNull);

                entity.HasOne(d => d.Tienda)
                    .WithMany(p => p.ArticuloTiendas)
                    .HasForeignKey(d => d.IdTienda)
                    .OnDelete(DeleteBehavior.ClientSetNull);
            });
        }
    }
}
