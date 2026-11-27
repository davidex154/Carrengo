using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace Carrengo.Models;

public partial class CarrengoContext : DbContext
{
    public CarrengoContext()
    {
    }

    public CarrengoContext(DbContextOptions<CarrengoContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Cargo> Cargos { get; set; }

    public virtual DbSet<Cliente> Clientes { get; set; }

    public virtual DbSet<Devolucione> Devoluciones { get; set; }

    public virtual DbSet<Empleado> Empleados { get; set; }

    public virtual DbSet<Inspeccione> Inspecciones { get; set; }

    public virtual DbSet<Pago> Pagos { get; set; }

    public virtual DbSet<Proveedore> Proveedores { get; set; }

    public virtual DbSet<Renta> Rentas { get; set; }

    public virtual DbSet<Seguro> Seguros { get; set; }

    public virtual DbSet<Vehiculo> Vehiculos { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        if (!optionsBuilder.IsConfigured)
        {
            // Servidor local predeterminado. Modificar si utilizas una instancia nombrada de SQL Server.
            optionsBuilder.UseSqlServer("Server=.;Database=Carrengo;Trusted_Connection=True;Encrypt=False;TrustServerCertificate=True;");
        }
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Cargo>(entity =>
        {
            entity.HasKey(e => e.IdCargo).HasName("PK__Cargos__6C9856251531B881");

            entity.HasIndex(e => e.NombreCargo, "UQ__Cargos__B281D7B5EF062EF4").IsUnique();

            entity.Property(e => e.Descripcion).HasMaxLength(200);
            entity.Property(e => e.NombreCargo).HasMaxLength(50);
        });

        modelBuilder.Entity<Cliente>(entity =>
        {
            entity.HasKey(e => e.IdCliente).HasName("PK__Clientes__D5946642258D1944");

            entity.HasIndex(e => e.Dui, "UQ__Clientes__C03671B9812B7CF3").IsUnique();

            entity.Property(e => e.DireccionCompleta).HasMaxLength(300);
            entity.Property(e => e.Dui)
                .HasMaxLength(15)
                .IsUnicode(false)
                .HasColumnName("DUI");
            entity.Property(e => e.Email).HasMaxLength(100);
            entity.Property(e => e.FechaRegistro)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.Nombre).HasMaxLength(100);
            entity.Property(e => e.NumeroLicencia)
                .HasMaxLength(30)
                .IsUnicode(false);
            entity.Property(e => e.Padecimientos).HasMaxLength(500);
            entity.Property(e => e.Pasaporte)
                .HasMaxLength(30)
                .IsUnicode(false);
            entity.Property(e => e.Sexo)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.Telefono)
                .HasMaxLength(20)
                .IsUnicode(false);
            entity.Property(e => e.TelefonoAdicional)
                .HasMaxLength(20)
                .IsUnicode(false);
            entity.Property(e => e.TipoSangre)
                .HasMaxLength(5)
                .IsUnicode(false);
        });

        modelBuilder.Entity<Devolucione>(entity =>
        {
            entity.HasKey(e => e.IdDevolucion).HasName("PK__Devoluci__7B3585A25FE87D13");

            entity.Property(e => e.CargoCombustible)
                .HasDefaultValue(0m)
                .HasColumnType("decimal(10, 2)");
            entity.Property(e => e.CargoDanios)
                .HasDefaultValue(0m)
                .HasColumnType("decimal(10, 2)");
            entity.Property(e => e.DiasRetraso).HasDefaultValue(0);
            entity.Property(e => e.EsTardia).HasDefaultValue(false);
            entity.Property(e => e.FechaDevolucion).HasColumnType("datetime");
            entity.Property(e => e.FechaDevolucionEsperada).HasColumnType("datetime");
            entity.Property(e => e.MontoMulta)
                .HasDefaultValue(0m)
                .HasColumnType("decimal(10, 2)");
            entity.Property(e => e.TotalCargosAdicionales)
                .HasComputedColumnSql("(([MontoMulta]+[CargoCombustible])+[CargoDanios])", true)
                .HasColumnType("decimal(12, 2)");

            entity.HasOne(d => d.IdInspeccionNavigation).WithMany(p => p.Devoluciones)
                .HasForeignKey(d => d.IdInspeccion)
                .OnDelete(DeleteBehavior.Cascade)
                .HasConstraintName("FK__Devolucio__IdIns__73BA3083");
        });

        modelBuilder.Entity<Empleado>(entity =>
        {
            entity.HasKey(e => e.IdEmpleado).HasName("PK__Empleado__CE6D8B9EAC1FA5B2");

            entity.HasIndex(e => e.Usuario, "UQ__Empleado__E3237CF70B4C6F38").IsUnique();

            entity.Property(e => e.Activo).HasDefaultValue(true);
            entity.Property(e => e.CargosGestion).HasDefaultValue(false);
            entity.Property(e => e.ClientesEditar).HasDefaultValue(false);
            entity.Property(e => e.ClientesEliminar).HasDefaultValue(false);
            entity.Property(e => e.ClientesGestion).HasDefaultValue(false);
            entity.Property(e => e.Contrasena).HasMaxLength(256);
            entity.Property(e => e.EmpleadosGestion).HasDefaultValue(false);
            entity.Property(e => e.EmpleadosPermisos).HasDefaultValue(false);
            entity.Property(e => e.FechaContratacion).HasDefaultValueSql("(getdate())");
            entity.Property(e => e.InspeccionesGestion).HasDefaultValue(false);
            entity.Property(e => e.Nombre).HasMaxLength(100);
            entity.Property(e => e.ProveedoresGestion).HasDefaultValue(false);
            entity.Property(e => e.RentasEditar).HasDefaultValue(false);
            entity.Property(e => e.RentasEliminar).HasDefaultValue(false);
            entity.Property(e => e.RentasGestion).HasDefaultValue(false);
            entity.Property(e => e.ReportesAcceso).HasDefaultValue(false);
            entity.Property(e => e.SegurosGestion).HasDefaultValue(false);
            entity.Property(e => e.Usuario).HasMaxLength(50);
            entity.Property(e => e.VehiculosEliminar).HasDefaultValue(false);
            entity.Property(e => e.VehiculosGestion).HasDefaultValue(false);

            entity.HasOne(d => d.IdCargoNavigation).WithMany(p => p.Empleados)
                .HasForeignKey(d => d.IdCargo)
                .OnDelete(DeleteBehavior.SetNull)
                .HasConstraintName("FK__Empleados__IdCar__3B75D760");
        });

        modelBuilder.Entity<Inspeccione>(entity =>
        {
            entity.HasKey(e => e.IdInspeccion).HasName("PK__Inspecci__2929253F45F5603A");

            entity.Property(e => e.Combustible)
                .HasMaxLength(20)
                .IsUnicode(false);
            entity.Property(e => e.Danios).HasMaxLength(1000);
            entity.Property(e => e.FechaInspeccion)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.Observaciones).HasMaxLength(1000);
            entity.Property(e => e.RutaFotos).HasMaxLength(500);
            entity.Property(e => e.Tipo)
                .HasMaxLength(20)
                .IsUnicode(false);

            entity.HasOne(d => d.IdEmpleadoNavigation).WithMany(p => p.Inspecciones)
                .HasForeignKey(d => d.IdEmpleado)
                .HasConstraintName("FK__Inspeccio__IdEmp__6FE99F9F");

            entity.HasOne(d => d.IdRentaNavigation).WithMany(p => p.Inspecciones)
                .HasForeignKey(d => d.IdRenta)
                .OnDelete(DeleteBehavior.Cascade)
                .HasConstraintName("FK__Inspeccio__IdRen__6EF57B66");
        });

        modelBuilder.Entity<Pago>(entity =>
        {
            entity.HasKey(e => e.IdPago).HasName("PK__Pagos__FC851A3AEF4E4114");

            entity.Property(e => e.Descuento)
                .HasDefaultValue(0m)
                .HasColumnType("decimal(10, 2)");
            entity.Property(e => e.Estado)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasDefaultValue("Completado");
            entity.Property(e => e.FechaPago)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.FormaPago)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.Impuestos)
                .HasDefaultValue(0m)
                .HasColumnType("decimal(10, 2)");
            entity.Property(e => e.Monto).HasColumnType("decimal(10, 2)");
            entity.Property(e => e.Promocion).HasMaxLength(100);
            entity.Property(e => e.TipoPago)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.Total)
                .HasComputedColumnSql("(([Monto]+[Impuestos])-[Descuento])", true)
                .HasColumnType("decimal(12, 2)");

            entity.HasOne(d => d.IdEmpleadoRegistraNavigation).WithMany(p => p.Pagos)
                .HasForeignKey(d => d.IdEmpleadoRegistra)
                .HasConstraintName("FK__Pagos__IdEmplead__6C190EBB");

            entity.HasOne(d => d.IdRentaNavigation).WithMany(p => p.Pagos)
                .HasForeignKey(d => d.IdRenta)
                .OnDelete(DeleteBehavior.Cascade)
                .HasConstraintName("FK__Pagos__IdRenta__6754599E");
        });

        modelBuilder.Entity<Proveedore>(entity =>
        {
            entity.HasKey(e => e.IdProveedor).HasName("PK__Proveedo__E8B631AFCCC721F9");

            entity.Property(e => e.Direccion).HasMaxLength(300);
            entity.Property(e => e.Email).HasMaxLength(100);
            entity.Property(e => e.FechaRegistro)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.NombreContacto).HasMaxLength(100);
            entity.Property(e => e.NombreEmpresa).HasMaxLength(100);
            entity.Property(e => e.Telefono)
                .HasMaxLength(20)
                .IsUnicode(false);
            entity.Property(e => e.TipoServicio).HasMaxLength(100);
        });

        modelBuilder.Entity<Renta>(entity =>
        {
            entity.HasKey(e => e.IdRenta).HasName("PK__Rentas__EF5EAAAD752D20AF");

            entity.HasIndex(e => e.NumeroContrato, "UQ__Rentas__DEF4EED767A31CDF").IsUnique();

            entity.Property(e => e.CostoSeguro).HasColumnType("decimal(10, 2)");
            entity.Property(e => e.DaniosPrevios).HasMaxLength(500);
            entity.Property(e => e.DiasRentados).HasComputedColumnSql("(datediff(day,[FechaHoraInicio],[FechaHoraFin]))", true);
            entity.Property(e => e.Estado)
                .HasMaxLength(20)
                .HasDefaultValue("Reservado");
            entity.Property(e => e.FechaHoraFin).HasColumnType("datetime");
            entity.Property(e => e.FechaHoraInicio).HasColumnType("datetime");
            entity.Property(e => e.FechaReserva)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.HorasRentadas).HasComputedColumnSql("(datediff(hour,[FechaHoraInicio],[FechaHoraFin]))", true);
            entity.Property(e => e.NumeroContrato)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.ObservacionesPrevias).HasMaxLength(1000);
            entity.Property(e => e.Placa)
                .HasMaxLength(15)
                .IsUnicode(false);
            entity.Property(e => e.PrecioPorDia).HasColumnType("decimal(10, 2)");
            entity.Property(e => e.PrecioPorHora).HasColumnType("decimal(10, 2)");
            entity.Property(e => e.RutaDocumentos).HasMaxLength(500);
            entity.Property(e => e.Subtotal).HasColumnType("decimal(10, 2)");
            entity.Property(e => e.TieneAlarma).HasDefaultValue(false);
            entity.Property(e => e.Total).HasColumnType("decimal(10, 2)");

            entity.HasOne(d => d.IdClienteNavigation).WithMany(p => p.Renta)
                .HasForeignKey(d => d.IdCliente)
                .OnDelete(DeleteBehavior.Cascade)
                .HasConstraintName("FK__Rentas__IdClient__5EBF139D");

            entity.HasOne(d => d.IdEmpleadoRegistraNavigation).WithMany(p => p.Renta)
                .HasForeignKey(d => d.IdEmpleadoRegistra)
                .HasConstraintName("FK__Rentas__IdEmplea__60A75C0F");

            entity.HasOne(d => d.IdSeguroNavigation).WithMany(p => p.Renta)
                .HasForeignKey(d => d.IdSeguro)
                .OnDelete(DeleteBehavior.SetNull)
                .HasConstraintName("FK__Rentas__IdSeguro__619B8048");

            entity.HasOne(d => d.PlacaNavigation).WithMany(p => p.Renta)
                .HasForeignKey(d => d.Placa)
                .OnDelete(DeleteBehavior.Cascade)
                .HasConstraintName("FK__Rentas__Placa__5FB337D6");
        });

        modelBuilder.Entity<Seguro>(entity =>
        {
            entity.HasKey(e => e.IdSeguro).HasName("PK__Seguros__730AB2BACBBC83D4");

            entity.Property(e => e.Activo).HasDefaultValue(true);
            entity.Property(e => e.Cobertura).HasMaxLength(300);
            entity.Property(e => e.Costo).HasColumnType("decimal(10, 2)");
            entity.Property(e => e.Descripcion).HasMaxLength(500);
            entity.Property(e => e.NumeroPoliza)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.Tipo)
                .HasMaxLength(50)
                .IsUnicode(false);

            entity.HasOne(d => d.IdProveedorNavigation).WithMany(p => p.Seguros)
                .HasForeignKey(d => d.IdProveedor)
                .OnDelete(DeleteBehavior.SetNull)
                .HasConstraintName("FK__Seguros__IdProve__59FA5E80");
        });

        modelBuilder.Entity<Vehiculo>(entity =>
        {
            entity.HasKey(e => e.Placa).HasName("PK__Vehiculo__8310F99CEFAB7715");

            entity.Property(e => e.Placa)
                .HasMaxLength(15)
                .IsUnicode(false);
            entity.Property(e => e.Color)
                .HasMaxLength(20)
                .IsUnicode(false);
            entity.Property(e => e.Estado)
                .HasMaxLength(20)
                .HasDefaultValue("Disponible");
            entity.Property(e => e.Kilometraje).HasDefaultValue(0);
            entity.Property(e => e.Marca).HasMaxLength(50);
            entity.Property(e => e.Modelo).HasMaxLength(50);
            entity.Property(e => e.PrecioPorDia).HasColumnType("decimal(10, 2)");
            entity.Property(e => e.PrecioPorHora).HasColumnType("decimal(10, 2)");
            entity.Property(e => e.Tipo).HasMaxLength(50);
            entity.Property(e => e.TipoTransmision)
                .HasMaxLength(20)
                .IsUnicode(false);
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
