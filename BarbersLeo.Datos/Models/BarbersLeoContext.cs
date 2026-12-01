using Microsoft.EntityFrameworkCore;
using BarbersLeo.Entidades;

namespace BarbersLeo.Datos.Models;

public partial class BarbersLeoContext : DbContext
{
    public BarbersLeoContext(DbContextOptions<BarbersLeoContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Cliente> Clientes { get; set; }

    public virtual DbSet<Estilista> Estilistas { get; set; }

    public virtual DbSet<Cita> Citas { get; set; }

    public virtual DbSet<Usuario> Usuarios { get; set; }

    public virtual DbSet<Servicio> Servicios { get; set; }

    public virtual DbSet<Especialidad> Especialidades { get; set; }

    public virtual DbSet<Horario> Horarios { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Cliente>(entity =>
        {
            entity.HasIndex(e => e.Documento, "UQ_Clientes_Documento").IsUnique();
            entity.HasIndex(e => e.UsuarioId, "UQ_Clientes_UsuarioId")
                .IsUnique()
                .HasFilter("[UsuarioId] IS NOT NULL");

            entity.Property(e => e.Correo).HasMaxLength(120);
            entity.Property(e => e.Documento).HasMaxLength(15).IsRequired(false);
            entity.Property(e => e.Nombre).HasMaxLength(100);
            entity.Property(e => e.Telefono).HasMaxLength(20);

            entity.HasOne(d => d.Usuario)
                .WithMany()
                .HasForeignKey(d => d.UsuarioId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("FK_Clientes_Usuarios");
        });

        modelBuilder.Entity<Estilista>(entity =>
        {
            entity.HasIndex(e => e.UsuarioId, "UQ_Estilistas_UsuarioId").IsUnique();

            entity.Property(e => e.Especialidad).HasMaxLength(40);
            entity.Property(e => e.Nombre).HasMaxLength(100);
            entity.Property(e => e.Imagen).HasMaxLength(200);

            entity.HasOne(d => d.Usuario)
                .WithMany()
                .HasForeignKey(d => d.UsuarioId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("FK_Estilistas_Usuarios");
        });

        modelBuilder.Entity<Horario>(entity =>
        {
            entity.HasIndex(e => new { e.EstilistaId, e.DiaSemana }, "UQ_Horarios_Estilista_Dia").IsUnique();

            entity.HasOne(d => d.Estilista).WithMany(p => p.Horarios)
                .HasForeignKey(d => d.EstilistaId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("FK_Horarios_Estilistas");
        });

        modelBuilder.Entity<Especialidad>(entity =>
        {
            entity.HasIndex(e => e.Nombre, "UQ_Especialidades_Nombre").IsUnique();
            entity.Property(e => e.Nombre).HasMaxLength(40);
        });

        modelBuilder.Entity<Servicio>(entity =>
        {
            entity.HasIndex(e => e.Nombre, "UQ_Servicios_Nombre").IsUnique();

            entity.Property(e => e.Nombre).HasMaxLength(40);
            entity.Property(e => e.Descripcion).HasMaxLength(240);
            entity.Property(e => e.Imagen).HasMaxLength(200);
            entity.Property(e => e.Precio).HasColumnType("decimal(8, 2)");
        });

        modelBuilder.Entity<Cita>(entity =>
        {
            entity.Property(e => e.Estado).HasMaxLength(20);
            entity.Property(e => e.Pago).HasMaxLength(20);
            entity.Property(e => e.Precio).HasColumnType("decimal(8, 2)");

            entity.HasOne(d => d.Cliente).WithMany(p => p.Citas)
                .HasForeignKey(d => d.ClienteId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("FK_Citas_Clientes");

            entity.HasOne(d => d.Estilista).WithMany(p => p.Citas)
                .HasForeignKey(d => d.EstilistaId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("FK_Citas_Estilistas");

            entity.HasOne(d => d.Servicio).WithMany(p => p.Citas)
                .HasForeignKey(d => d.ServicioId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("FK_Citas_Servicios");
        });

        modelBuilder.Entity<Usuario>(entity =>
        {
            entity.HasIndex(e => e.Correo, "UQ_Usuarios_Correo").IsUnique();

            entity.Property(e => e.ClaveHash).HasMaxLength(200);
            entity.Property(e => e.Correo).HasMaxLength(120);
            entity.Property(e => e.Rol).HasMaxLength(40);
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
