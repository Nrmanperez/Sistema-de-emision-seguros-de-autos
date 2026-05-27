using Microsoft.EntityFrameworkCore;
using SistemaEmisionSegurosLafise.Domain.Entities;

namespace SistemaEmisionSegurosLafise.Infrastructure.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<Cliente> Clientes => Set<Cliente>();
    public DbSet<Vehiculo> Vehiculos => Set<Vehiculo>();
    public DbSet<Cobertura> Coberturas => Set<Cobertura>();
    public DbSet<Poliza> Polizas => Set<Poliza>();
    public DbSet<PolizaCobertura> PolizaCoberturas => Set<PolizaCobertura>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Cliente>(e =>
        {
            e.HasKey(c => c.Id);
            e.Property(c => c.Nombre).IsRequired().HasMaxLength(150);
            e.Property(c => c.Identificacion).IsRequired().HasMaxLength(20);
            e.Property(c => c.Correo).IsRequired().HasMaxLength(200);
            e.HasIndex(c => c.Identificacion).IsUnique();
        });

        modelBuilder.Entity<Vehiculo>(e =>
        {
            e.HasKey(v => v.Id);
            e.Property(v => v.Placa).IsRequired().HasMaxLength(20);
            e.Property(v => v.Marca).IsRequired().HasMaxLength(100);
            e.Property(v => v.Modelo).IsRequired().HasMaxLength(100);
            e.Property(v => v.ValorComercial).HasColumnType("decimal(18,2)");
        });

        modelBuilder.Entity<Cobertura>(e =>
        {
            e.HasKey(c => c.Id);
            e.Property(c => c.Nombre).IsRequired().HasMaxLength(150);
            e.Property(c => c.MontoCobertura).HasColumnType("decimal(18,2)");
        });

        modelBuilder.Entity<Poliza>(e =>
        {
            e.HasKey(p => p.Id);
            e.Property(p => p.NumeroPoliza).IsRequired().HasMaxLength(30);
            e.HasIndex(p => p.NumeroPoliza).IsUnique();
            e.Property(p => p.FechaEmision).IsRequired();
            e.Property(p => p.SumaAsegurada).HasColumnType("decimal(18,2)");
            e.Property(p => p.PrimaTotal).HasColumnType("decimal(18,2)");

            e.HasOne(p => p.Cliente)
                .WithMany(c => c.Polizas)
                .HasForeignKey(p => p.ClienteId)
                .OnDelete(DeleteBehavior.Restrict);

            e.HasOne(p => p.Vehiculo)
                .WithMany(v => v.Polizas)
                .HasForeignKey(p => p.VehiculoId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<PolizaCobertura>(e =>
        {
            e.HasKey(pc => new { pc.PolizaId, pc.CoberturaId });

            e.HasOne(pc => pc.Poliza)
                .WithMany(p => p.PolizaCoberturas)
                .HasForeignKey(pc => pc.PolizaId);

            e.HasOne(pc => pc.Cobertura)
                .WithMany(c => c.PolizaCoberturas)
                .HasForeignKey(pc => pc.CoberturaId);
        });

        modelBuilder.Entity<Cobertura>().HasData(
            new Cobertura { Id = 1, Nombre = "Robo",                   MontoCobertura = 1500.00m },
            new Cobertura { Id = 2, Nombre = "Choque",                 MontoCobertura = 2000.00m },
            new Cobertura { Id = 3, Nombre = "Responsabilidad Civil",  MontoCobertura = 1000.00m },
            new Cobertura { Id = 4, Nombre = "Daños Naturales",        MontoCobertura = 800.00m  },
            new Cobertura { Id = 5, Nombre = "Asistencia Vial",        MontoCobertura = 300.00m  }
        );

        modelBuilder.Entity<Cliente>().HasData(
            new Cliente { Id = 1, Nombre = "Juan Carlos Pérez",    Identificacion = "0801199012345", Correo = "jcperez@email.com" },
            new Cliente { Id = 2, Nombre = "María López Rodríguez",Identificacion = "0501198067890", Correo = "mlopez@email.com"  },
            new Cliente { Id = 3, Nombre = "Empresa ABC S.A.",     Identificacion = "RTN-1234567890",Correo = "admin@empresaabc.com" }
        );
    }
}
