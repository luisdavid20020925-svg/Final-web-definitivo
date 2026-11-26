using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;
using RestauranteApi.Modelos;

namespace RestauranteApi.Datos;

// Configuración EF Core para SQLite. La cadena de conexión se configura en Program.cs.
public partial class RestauranteDbContext : DbContext
{
    public RestauranteDbContext(DbContextOptions<RestauranteDbContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Cliente> Clientes { get; set; }

    public virtual DbSet<Mesa> Mesas { get; set; }

    public virtual DbSet<Mesero> Meseros { get; set; }

    public virtual DbSet<Reserva> Reservas { get; set; }

    public virtual DbSet<Usuario> Usuarios { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Cliente>(entity =>
        {
            entity.HasIndex(e => e.Dni, "UQ_Clientes_Dni").IsUnique();

            entity.Property(e => e.Dni)
                .HasMaxLength(8)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.NombreCompleto).HasMaxLength(100);
            entity.Property(e => e.Telefono)
                .HasMaxLength(20)
                .IsUnicode(false);
        });

        modelBuilder.Entity<Mesa>(entity =>
        {
            entity.HasIndex(e => e.Numero, "UQ_Mesas_Numero").IsUnique();

            entity.HasOne(d => d.Mesero).WithMany(p => p.Mesas)
                .HasForeignKey(d => d.MeseroId)
                .HasConstraintName("FK_Mesas_Meseros");
        });

        modelBuilder.Entity<Mesero>(entity =>
        {
            entity.HasIndex(e => e.Dni, "UQ_Meseros_Dni").IsUnique();

            entity.Property(e => e.Dni)
                .HasMaxLength(8)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.NombreCompleto).HasMaxLength(100);
            entity.Property(e => e.Telefono)
                .HasMaxLength(20)
                .IsUnicode(false);
        });

        modelBuilder.Entity<Reserva>(entity =>
        {
            entity.Property(e => e.Estado)
                .HasMaxLength(15)
                .IsUnicode(false);

            entity.HasOne(d => d.Cliente).WithMany(p => p.Reservas)
                .HasForeignKey(d => d.ClienteId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Reservas_Clientes");

            entity.HasOne(d => d.Mesa).WithMany(p => p.Reservas)
                .HasForeignKey(d => d.MesaId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Reservas_Mesas");

            entity.HasOne(d => d.MeseroAtencion).WithMany(p => p.Reservas)
                .HasForeignKey(d => d.MeseroAtencionId)
                .HasConstraintName("FK_Reservas_Meseros");
        });

        modelBuilder.Entity<Usuario>(entity =>
        {
            entity.HasIndex(e => e.Correo, "UQ_Usuarios_Correo").IsUnique();

            entity.Property(e => e.ClaveHash)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.Correo)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.Rol)
                .HasMaxLength(10)
                .IsUnicode(false);

            entity.HasOne(d => d.Cliente).WithMany(p => p.Usuarios)
                .HasForeignKey(d => d.ClienteId)
                .OnDelete(DeleteBehavior.Cascade)
                .HasConstraintName("FK_Usuarios_Clientes");

            entity.HasOne(d => d.Mesero).WithMany(p => p.Usuarios)
                .HasForeignKey(d => d.MeseroId)
                .HasConstraintName("FK_Usuarios_Meseros");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
