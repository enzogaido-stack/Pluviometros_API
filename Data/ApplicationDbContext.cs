using Microsoft.EntityFrameworkCore;
using Pluviometros_API.Models;

namespace Pluviometros_API.Data
{
    public partial class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext()
        {
        }

        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        // ✅ Tablas principales
        public virtual DbSet<Productore> Productores { get; set; }
        public virtual DbSet<Provincia> Provincias { get; set; }
        public virtual DbSet<Registrodato> Registrodatos { get; set; }
        public virtual DbSet<LecturasPluviometro> LecturasPluviometros { get; set; }
        public virtual DbSet<Usuario> Usuarios { get; set; } // 👈 NUEVA TABLA

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // 🔹 Provincias
            modelBuilder.Entity<Provincia>(entity =>
            {
                entity.HasKey(e => e.Id).HasName("provincias_pkey");
                entity.ToTable("provincias");
                entity.HasIndex(e => e.Nombre, "provincias_nombre_key").IsUnique();
                entity.Property(e => e.Id).HasColumnName("id");
                entity.Property(e => e.Nombre).HasColumnName("nombre");
            });

            // 🔹 Productores
            modelBuilder.Entity<Productore>(entity =>
            {
                entity.HasKey(e => e.Id).HasName("productores_pkey");
                entity.ToTable("productores");

                entity.Property(e => e.Id).HasColumnName("id");
                entity.Property(e => e.NombreProductor).HasColumnName("nombre_productor");
                entity.Property(e => e.ProvinciaId).HasColumnName("provincia_id");

                entity.HasOne(d => d.Provincia)
                    .WithMany(p => p.Productores)
                    .HasForeignKey(d => d.ProvinciaId)
                    .HasConstraintName("productores_provincia_id_fkey");
            });

            // 🔹 Registrodatos
            modelBuilder.Entity<Registrodato>(entity =>
            {
                entity.HasKey(e => e.Id).HasName("registrodatos_pkey");
                entity.ToTable("registrodatos");

                entity.HasIndex(e => e.Dni, "registrodatos_dni_key").IsUnique();
                entity.HasIndex(e => e.Telefono, "registrodatos_telefono_key").IsUnique();

                entity.Property(e => e.Id).HasColumnName("id");
                entity.Property(e => e.Dni).HasColumnName("dni");
                entity.Property(e => e.Nombre).HasColumnName("nombre");
                entity.Property(e => e.Telefono).HasColumnName("telefono");
                entity.Property(e => e.ProductorId).HasColumnName("productor_id");

                entity.HasOne(d => d.Productor)
                    .WithMany(p => p.Registrodatos)
                    .HasForeignKey(d => d.ProductorId)
                    .HasConstraintName("registrodatos_productor_id_fkey");
            });

            // 🔹 LecturasPluviometros
            modelBuilder.Entity<LecturasPluviometro>(entity =>
            {
                entity.HasKey(e => e.Id).HasName("lecturas_pluviometros_pkey");
                entity.ToTable("lecturas_pluviometros");

                entity.HasIndex(e => new { e.ProductorId, e.Fecha }, "idx_lecturas_productor_fecha");

                entity.Property(e => e.Id).HasColumnName("id");
                entity.Property(e => e.Fecha).HasColumnName("fecha");
                entity.Property(e => e.Latitud).HasPrecision(9, 6).HasColumnName("latitud");
                entity.Property(e => e.Longitud).HasPrecision(9, 6).HasColumnName("longitud");
                entity.Property(e => e.MilimetrosLluvia).HasPrecision(5, 1).HasColumnName("milimetros_lluvia");
                entity.Property(e => e.NumeroVinculado).HasColumnName("numero_vinculado");
                entity.Property(e => e.ProductorId).HasColumnName("productor_id");
                entity.Property(e => e.RegistrodatosId).HasColumnName("registrodatos_id");

                // 🔹 Relación con Productores
                entity.HasOne(d => d.Productor)
                    .WithMany(p => p.LecturasPluviometros)
                    .HasForeignKey(d => d.ProductorId)
                    .HasConstraintName("lecturas_pluviometros_productor_id_fkey");

                // 🔹 Relación con Registrodatos
                entity.HasOne(d => d.Registrodatos)
                    .WithMany(p => p.LecturasPluviometros)
                    .HasForeignKey(d => d.RegistrodatosId)
                    .HasConstraintName("lecturas_pluviometros_registrodatos_id_fkey");
            });

            // 🔹 Usuarios (login)
            modelBuilder.Entity<Usuario>(entity =>
            {
                entity.HasKey(e => e.Id).HasName("usuarios_pkey");
                entity.ToTable("usuarios");

                entity.HasIndex(e => e.Username, "usuarios_username_key").IsUnique();

                entity.Property(e => e.Id).HasColumnName("id");
                entity.Property(e => e.Username).HasColumnName("username");
                entity.Property(e => e.PasswordHash).HasColumnName("password_hash");
            });

            OnModelCreatingPartial(modelBuilder);
        }

        partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
    }
}
