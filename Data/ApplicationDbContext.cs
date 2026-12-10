
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using APIMateriales2026Rista.Models;

public class ApplicationDbContext : IdentityDbContext<ApplicationUser>
{
    public ApplicationDbContext(
        DbContextOptions<ApplicationDbContext> options)
        : base(options)
    {
    }

    public DbSet<Material> Materiales { get; set; }

    public DbSet<Producto> Productos { get; set; }

    public DbSet<Rubro> Rubros { get; set; }

    public DbSet<MaterialProducto> MaterialProductos { get; set; }

    public DbSet<OrdenProduccion> OrdenesProduccion { get; set; }

    public DbSet<DetalleOrdenProduccion> DetallesOrdenProduccion { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // RELACIÓN MATERIALPRODUCTO - PRODUCTO
    modelBuilder.Entity<MaterialProducto>()
    .HasOne(mp => mp.Producto)
    .WithMany(p => p.MaterialProductos)
    .HasForeignKey(mp => mp.ProductoID)
    .OnDelete(DeleteBehavior.Cascade);

        // RELACIÓN MATERIALPRODUCTO - MATERIAL
        modelBuilder.Entity<MaterialProducto>()
            .HasOne(mp => mp.Material)
            .WithMany(m => m.MaterialProductos)
            .HasForeignKey(mp => mp.MaterialID)
            .OnDelete(DeleteBehavior.NoAction);

        // RELACIÓN ORDENPRODUCCION - PRODUCTO
        modelBuilder.Entity<OrdenProduccion>()
            .HasOne(o => o.Producto)
            .WithMany()
            .HasForeignKey(o => o.ProductoID)
            .OnDelete(DeleteBehavior.NoAction);

        // RELACIÓN DETALLEORDEN - ORDENPRODUCCION
        modelBuilder.Entity<DetalleOrdenProduccion>()
            .HasOne(d => d.OrdenProduccion)
            .WithMany(o => o.Detalles)
            .HasForeignKey(d => d.OrdenProduccionID)
            .OnDelete(DeleteBehavior.Cascade);

        // RELACIÓN DETALLEORDEN - MATERIAL
        modelBuilder.Entity<DetalleOrdenProduccion>()
            .HasOne(d => d.Material)
            .WithMany()
            .HasForeignKey(d => d.MaterialID)
            .OnDelete(DeleteBehavior.NoAction);
    }
}
