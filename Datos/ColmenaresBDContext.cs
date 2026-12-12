using ColmenaresApp_PI.Datos.Entidades;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace ColmenaresApp_PI.Datos
{
    /// <summary>
    /// Representa la conexión entre la aplicación y la base de datos.
    /// Configura las entidades, columnas y relaciones utilizadas por Entity Framework.
    /// </summary>
    public class ColmenaresBDContext : DbContext
    {
        public ColmenaresBDContext(
            DbContextOptions<ColmenaresBDContext> options) : base(options)
        {
        }

        // Representa la tabla de usuarios.
        public DbSet<Usuario> Usuarios { get; set; }

        // Representa la tabla de roles.
        public DbSet<Rol> Roles { get; set; }

        // Representa la tabla de lotes de apiarios.
        public DbSet<LoteApiario> LotesApiario { get; set; }

        // Representa la tabla de colmenas.
        public DbSet<Colmena> Colmenas { get; set; }

        /// <summary>
        /// Configura cómo se relacionan las entidades C# con las tablas de MySQL.
        /// </summary>
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // CONFIGURACIÓN DE LA TABLA ROLES

            modelBuilder.Entity<Rol>(entidad =>
            {
                entidad.ToTable("roles");

                entidad.HasKey(r => r.IdRol);

                entidad.Property(r => r.IdRol)
                    .HasColumnName("id_rol");

                entidad.Property(r => r.NombreRol)
                    .HasColumnName("nombre_rol")
                    .HasMaxLength(60)
                    .IsRequired();

                entidad.Property(r => r.CodigoRol)
                    .HasColumnName("codigo_rol")
                    .HasMaxLength(20);

                entidad.HasIndex(r => r.CodigoRol)
                    .IsUnique();

                entidad.Property(r => r.DescripcionRol)
                    .HasColumnName("descripcion")
                    .HasMaxLength(255)
                    .IsRequired();
            });

            // CONFIGURACIÓN DE LA TABLA USUARIOS

            modelBuilder.Entity<Usuario>(entidad =>
            {
                entidad.ToTable("usuarios");

                entidad.HasKey(u => u.IdUsuario);

                entidad.Property(u => u.IdUsuario)
                    .HasColumnName("id_usuario");

                entidad.Property(u => u.NombreUsuario)
                    .HasColumnName("nombres")
                    .HasMaxLength(100)
                    .IsRequired();

                entidad.Property(u => u.UsuarioLogin)
                    .HasColumnName("usuario_login")
                    .HasMaxLength(50)
                    .IsRequired();

                entidad.HasIndex(u => u.UsuarioLogin)
                    .IsUnique();

                entidad.Property(u => u.ClaveHash)
                    .HasColumnName("clave_hash")
                    .HasMaxLength(64)
                    .IsRequired();

                entidad.Property(u => u.TelefonoEncriptado)
                    .HasColumnName("telefono_encriptado")
                    .HasColumnType("varbinary(255)");

                entidad.Property(u => u.IdRol)
                    .HasColumnName("id_rol");

                entidad.Property(u => u.Estado)
                    .HasColumnName("estado")
                    .HasColumnType("enum('ACTIVO','INACTIVO')")
                    .HasDefaultValue("ACTIVO")
                    .IsRequired();

                // Relación: un rol puede pertenecer a varios usuarios.
                entidad.HasOne(u => u.Rol)
                    .WithMany(r => r.Usuarios)
                    .HasForeignKey(u => u.IdRol)
                    .HasConstraintName("fk_usuario_rol")
                    .OnDelete(DeleteBehavior.Restrict);
            });

            // CONFIGURACIÓN DE LA TABLA LOTES_APIARIO

            modelBuilder.Entity<LoteApiario>(entidad =>
            {
                entidad.ToTable("lotes_apiario");

                entidad.HasKey(l => l.IdLoteApiario);

                entidad.Property(l => l.IdLoteApiario)
                    .HasColumnName("id_lote_apiario");

                entidad.Property(l => l.CodigoSector)
                    .HasColumnName("codigo_sector")
                    .HasMaxLength(20)
                    .IsRequired();

                entidad.HasIndex(l => l.CodigoSector)
                    .IsUnique();

                entidad.Property(l => l.ZonaReferencia)
                    .HasColumnName("zona_referencia")
                    .HasMaxLength(100)
                    .HasDefaultValue("Santo Domingo")
                    .IsRequired();

                entidad.Property(l => l.CantidadColmenas)
                    .HasColumnName("cantidad_colmenas")
                    .IsRequired();
            });

            // CONFIGURACIÓN DE LA TABLA COLMENAS

            modelBuilder.Entity<Colmena>(entidad =>
            {
                entidad.ToTable("colmenas");

                entidad.HasKey(c => c.IdColmena);

                entidad.Property(c => c.IdColmena)
                    .HasColumnName("id_colmena");

                entidad.Property(c => c.CodigoColmena)
                    .HasColumnName("codigo_colmena")
                    .HasMaxLength(20)
                    .IsRequired();

                entidad.HasIndex(c => c.CodigoColmena)
                    .IsUnique();

                entidad.Property(c => c.TipoFloracionPredominante)
                    .HasColumnName("tipo_floracion_predominante")
                    .HasMaxLength(60)
                    .IsRequired();

                entidad.Property(c => c.EstadoOperativo)
                    .HasColumnName("estado_operativo")
                    .HasColumnType(
                        "enum('ACTIVA','EN_TRATAMIENTO','ENJAMBRADA','INACTIVA')")
                    .HasDefaultValue("ACTIVA")
                    .IsRequired();

                entidad.Property(c => c.IdLoteApiario)
                    .HasColumnName("id_lote_apiario");

                // Relación: un lote puede contener varias colmenas.
                entidad.HasOne(c => c.LoteApiario)
                    .WithMany(l => l.Colmenas)
                    .HasForeignKey(c => c.IdLoteApiario)
                    .HasConstraintName("fk_colmena_lote")
                    .OnDelete(DeleteBehavior.Restrict);
            });
        }
    }
}
