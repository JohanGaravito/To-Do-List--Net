using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace PruebaAngular_Net.Model
{
    public class DBContext : DbContext
    {
        public DBContext(DbContextOptions<DBContext> options) : base(options) { }

        public DbSet<Usuario> Usuario { get; set; }
        public DbSet<Tarea> Tarea { get; set; }

        protected override void OnModelCreating(ModelBuilder mb)
        {
            // ===== Tabla: Tarea =====
            mb.Entity<Tarea>(e =>
            {
                e.ToTable("Tarea", "dbo");

                e.HasKey(x => x.IdTarea);

                e.Property(x => x.Titulo)
                    .HasMaxLength(150)
                    .IsRequired()
                    .IsUnicode(false);

                e.Property(x => x.Descripcion)
                    .HasColumnType("varchar(max)")
                    .IsUnicode(false);

                e.Property(x => x.Estado)
                    .HasMaxLength(20)
                    .IsRequired()
                    .IsUnicode(false);

                e.Property(x => x.FechaCreacion)
                    .HasColumnType("datetime")
                    .HasDefaultValueSql("GETDATE()");

                e.Property(x => x.FechaActualizacion)
                    .HasColumnType("datetime");

                e.HasCheckConstraint("CK_Tarea_Estado", "[Estado] IN ('Pendiente','Completada')");
            });

            // ===== Tabla: Usuario =====
            mb.Entity<Usuario>(e =>
            {
                e.ToTable("Usuario", "dbo");

                e.HasKey(x => x.IdUsuario);

                e.Property(x => x.IdUsuario)
                    .ValueGeneratedOnAdd();

                e.Property(x => x.Nombre)
                    .IsRequired()
                    .HasMaxLength(40)
                    .IsUnicode(false);

                e.Property(x => x.Email)
                    .IsRequired()
                    .HasMaxLength(40)
                    .IsUnicode(false);

                e.HasIndex(x => x.Email)
                    .IsUnique();

                e.Property(x => x.Contrasena)
                    .IsRequired()
                    .HasMaxLength(255)
                    .IsUnicode(false);

                e.Property(x => x.Activo)
                    .IsRequired()
                    .HasMaxLength(40)
                    .IsUnicode(false);

                e.Property(x => x.FechaRegistro)
                    .HasColumnType("datetime")
                    .HasDefaultValueSql("GETDATE()");
            });
        }

    }
}
