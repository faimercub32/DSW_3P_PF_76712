using DSW_3P_PF_76712.Models;
using Microsoft.EntityFrameworkCore;

namespace DSW_3P_PF_76712.Data;

public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<Usuario> Usuarios => Set<Usuario>();
    public DbSet<Categoria> Categorias => Set<Categoria>();
    public DbSet<Producto> Productos => Set<Producto>();
    public DbSet<Direccion> Direcciones => Set<Direccion>();
    public DbSet<Carrito> Carritos => Set<Carrito>();
    public DbSet<DetalleCarrito> DetallesCarrito => Set<DetalleCarrito>();
    public DbSet<Pedido> Pedidos => Set<Pedido>();
    public DbSet<DetallePedido> DetallesPedido => Set<DetallePedido>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        var usuario = modelBuilder.Entity<Usuario>();
        usuario.Property(x => x.Nombre).HasMaxLength(100);
        usuario.Property(x => x.Correo).HasMaxLength(254);
        usuario.Property(x => x.PasswordHash).HasMaxLength(500);
        usuario.Property(x => x.Rol).HasMaxLength(20);
        usuario.HasIndex(x => x.Correo).IsUnique();
        usuario.HasOne(x => x.Carrito).WithOne().HasForeignKey<Carrito>(x => x.UsuarioId);

        var categoria = modelBuilder.Entity<Categoria>();
        categoria.Property(x => x.Nombre).HasMaxLength(100);
        categoria.Property(x => x.Descripcion).HasMaxLength(500);

        var producto = modelBuilder.Entity<Producto>();
        producto.Property(x => x.Nombre).HasMaxLength(150);
        producto.Property(x => x.Descripcion).HasMaxLength(1000);
        producto.Property(x => x.ImagenUrl).HasMaxLength(500);
        producto.Property(x => x.Precio).HasPrecision(18, 2);
        producto.HasOne(x => x.Categoria).WithMany().HasForeignKey(x => x.CategoriaId)
            .OnDelete(DeleteBehavior.Restrict);
        producto.ToTable(t =>
        {
            t.HasCheckConstraint("CK_Productos_Stock", "[Stock] >= 0");
            t.HasCheckConstraint("CK_Productos_Precio", "[Precio] > 0");
        });

        var direccion = modelBuilder.Entity<Direccion>();
        direccion.Property(x => x.Destinatario).HasMaxLength(100);
        direccion.Property(x => x.Calle).HasMaxLength(180);
        direccion.Property(x => x.Colonia).HasMaxLength(100);
        direccion.Property(x => x.Ciudad).HasMaxLength(100);
        direccion.Property(x => x.Estado).HasMaxLength(100);
        direccion.Property(x => x.CodigoPostal).HasMaxLength(12);
        direccion.HasOne<Usuario>().WithMany().HasForeignKey(x => x.UsuarioId);
        direccion.HasIndex(x => x.UsuarioId);
        direccion.HasIndex(x => new { x.UsuarioId, x.Predeterminada }).IsUnique()
            .HasFilter("[Predeterminada] = 1");

        var detalleCarrito = modelBuilder.Entity<DetalleCarrito>();
        detalleCarrito.HasIndex(x => new { x.CarritoId, x.ProductoId }).IsUnique();
        detalleCarrito.HasOne(x => x.Producto).WithMany().HasForeignKey(x => x.ProductoId)
            .OnDelete(DeleteBehavior.Restrict);
        detalleCarrito.ToTable(t => t.HasCheckConstraint("CK_DetallesCarrito_Cantidad", "[Cantidad] > 0"));

        var pedido = modelBuilder.Entity<Pedido>();
        pedido.Property(x => x.Folio).HasMaxLength(36);
        pedido.Property(x => x.Estado).HasConversion<string>().HasMaxLength(20);
        pedido.Property(x => x.DireccionEnvio).HasMaxLength(650);
        pedido.Property(x => x.Subtotal).HasPrecision(18, 2);
        pedido.Property(x => x.Envio).HasPrecision(18, 2);
        pedido.Property(x => x.Total).HasPrecision(18, 2);
        pedido.HasIndex(x => x.Folio).IsUnique();
        pedido.HasIndex(x => new { x.UsuarioId, x.Id });
        pedido.HasIndex(x => x.Estado);
        pedido.HasOne<Usuario>().WithMany().HasForeignKey(x => x.UsuarioId)
            .OnDelete(DeleteBehavior.Restrict);

        var detallePedido = modelBuilder.Entity<DetallePedido>();
        detallePedido.Property(x => x.NombreProducto).HasMaxLength(150);
        detallePedido.Property(x => x.PrecioUnitario).HasPrecision(18, 2);
        detallePedido.Property(x => x.Importe).HasPrecision(18, 2);
        detallePedido.HasIndex(x => new { x.PedidoId, x.ProductoId }).IsUnique();
        detallePedido.HasOne(x => x.Producto).WithMany().HasForeignKey(x => x.ProductoId)
            .OnDelete(DeleteBehavior.Restrict);
        detallePedido.ToTable(t => t.HasCheckConstraint("CK_DetallesPedido_Cantidad", "[Cantidad] > 0"));
    }
}
