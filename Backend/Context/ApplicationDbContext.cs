using Microsoft.EntityFrameworkCore;
using Backend.Entities.Inventarios;
using Backend.Entities.Facturacion;
using Backend.Entities.CuentasPorCobrar;
using Backend.Entities.Contabilidad;
using Backend.Entities.Comun;

namespace Backend.Context
{
    public class ApplicationDbContext :DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options) { }

        // Módulo Inventarios
        public DbSet<Articulo> Articulos { get; set; }
        public DbSet<TipoMovimientoInventario> TipoMovimientoInventario { get; set; }
        public DbSet<CabeceraComprobanteInventario> CabeceraComprobanteInventario { get; set; }
        public DbSet<DetalleComprobanteInventario> DetalleComprobanteInventario { get; set; }

        // Módulo Facturación
        public DbSet<Cliente> Clientes { get; set; }
        public DbSet<CiudadEntrega> CiudadEntrega { get; set; }
        public DbSet<CabeceraFactura> CabeceraFactura { get; set; }
        public DbSet<DetalleFactura> DetalleFactura { get; set; }

        // Módulo CxC
        public DbSet<Cobrador> Cobradores { get; set; }
        public DbSet<FormaPago> FormaPago { get; set; }
        public DbSet<CabeceraCuentasPorCobrar> CabeceraCuentasPorCobrar { get; set; }
        public DbSet<DetallePago> DetallePagos { get; set; }

        // Módulo Contabilidad
        public DbSet<TipoCuenta> TipoCuenta { get; set; }
        public DbSet<Cuenta> Cuentas { get; set; }
        public DbSet<CabeceraComprobanteContable> CabeceraComprobanteContable { get; set; }
        public DbSet<DetalleComprobanteContable> DetalleComprobanteContable { get; set; }

        // Tabla común
        public DbSet<Usuario> Usuarios { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            
            base.OnModelCreating(modelBuilder);

            /*
            // Configuración de la relación entre Comprobante y TipoMovimiento
            modelBuilder.Entity<CabeceraComprobanteInventario>()
                .HasOne(c => c.TipoMovimientoInventario) // Un comprobante tiene UN tipo de movimiento
                .WithMany(t => t.Comprobantes)         // Un tipo de movimiento puede estar en MUCHOS comprobantes
                .HasForeignKey(c => c.TipoMovimiento); // La clave foránea en la tabla de Comprobantes es la propiedad 'TipoMovimiento'

            // --- También es bueno configurar la otra relación ---
            modelBuilder.Entity<DetalleComprobanteInventario>()
                .HasOne(d => d.Cabecera)
                .WithMany(c => c.Detalles)
                .HasForeignKey(d => d.NumeroComprobante);

            modelBuilder.Entity<DetalleComprobanteInventario>()
                .HasOne(d => d.Articulo)
                .WithMany(a => a.DetallesComprobante) // Asegúrate de tener esta propiedad de navegación en tu entidad Articulo
                .HasForeignKey(d => d.CodigoArticulo);
            */



        }
    }
}
