using Microsoft.EntityFrameworkCore;
using Turnero.Entidades;
using Turnero.Enums;

namespace Turnero.Modelo
{
    public class TurneroContext : DbContext
    {
        public TurneroContext(DbContextOptions<TurneroContext> options) : base(options)
        {
        }

        public DbSet<Turno> Turnos { get; set; }
        public DbSet<TipoServicio> TiposServicio { get; set; }
        public DbSet<Estacion> Estaciones { get; set; }
        public DbSet<Estado> Estados { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<TipoServicio>(entity =>
            {
                entity.ToTable("TiposServicio");
                entity.HasKey(ts => ts.IdTipoServicio);
                entity.Property(ts => ts.NombreServicio)
                      .IsRequired()
                      .HasMaxLength(100);

                // Siglas: obligatorias y de máximo 3 caracteres (varchar(3) en la BD)
                entity.Property(ts => ts.Siglas)
                      .IsRequired()
                      .HasMaxLength(3);

                // Únicas porque forman el NumeroTurno ("CAJ-005"): si dos servicios compartieran
                // siglas, el mismo número aparecería dos veces en un día
                entity.HasIndex(ts => ts.Siglas).IsUnique();
            });

            modelBuilder.Entity<Turno>(entity =>
            {
                entity.ToTable("Turnos");
                entity.HasKey(t => t.IdTurno);

                entity.Property(t => t.NumeroTurno)
                      .IsRequired()
                      .HasMaxLength(20);

                entity.Property(t => t.FechaEmision).IsRequired();

                entity.Property(t => t.Consecutivo).IsRequired();
                entity.Property(t => t.FechaTurno).IsRequired();

                // Índice único: no puede repetirse un consecutivo para el mismo tipo de servicio
                // en el mismo día (la BD rechaza duplicados aunque dos turnos se creen a la vez).
                // También acelera la búsqueda del último turno del día.
                entity.HasIndex(t => new { t.IdTipoServicio, t.FechaTurno, t.Consecutivo })
                      .IsUnique();

                // Turno * -> 1 TipoServicio
                entity.HasOne(t => t.TipoServicio)
                      .WithMany()
                      .HasForeignKey(t => t.IdTipoServicio)
                      .IsRequired()
                      .OnDelete(DeleteBehavior.Restrict);

                // Turno * -> 1 Estado, referenciando NumeroEstatus para que el turno guarde el valor del enum
                entity.HasOne(t => t.Estado)
                      .WithMany()
                      .HasForeignKey(t => t.NumeroEstatus)
                      .HasPrincipalKey(e => e.NumeroEstatus)
                      .IsRequired()
                      .OnDelete(DeleteBehavior.Restrict);
            });

            modelBuilder.Entity<Estado>(entity =>
            {
                entity.ToTable("Estados");
                entity.HasKey(e => e.IdEstado);

                // Única, porque es la clave que referencian los turnos
                entity.HasAlternateKey(e => e.NumeroEstatus);

                entity.Property(e => e.Estatus)
                      .IsRequired()
                      .HasMaxLength(50);

                // Catálogo fijo: debe coincidir con los valores del enum TurnoStatus
                entity.HasData(
                    new Estado { IdEstado = 1, NumeroEstatus = TurnoStatus.Esperando, Estatus = "Esperando" },
                    new Estado { IdEstado = 2, NumeroEstatus = TurnoStatus.Llamando, Estatus = "Llamando" },
                    new Estado { IdEstado = 3, NumeroEstatus = TurnoStatus.EnServicio, Estatus = "En servicio" },
                    new Estado { IdEstado = 4, NumeroEstatus = TurnoStatus.Completado, Estatus = "Completado" },
                    new Estado { IdEstado = 5, NumeroEstatus = TurnoStatus.Cancelado, Estatus = "Cancelado" },
                    new Estado { IdEstado = 6, NumeroEstatus = TurnoStatus.NoShow, Estatus = "No se presentó" });
            });

            modelBuilder.Entity<Estacion>(entity =>
            {
                entity.ToTable("Estaciones");
                entity.HasKey(e => e.IdEstacion);

                entity.Property(e => e.NombreEstacion)
                      .IsRequired()
                      .HasMaxLength(100);

                // Estacion * -> 0..1 Turno (turno que atiende actualmente; puede estar libre)
                entity.HasOne(e => e.TurnoActual)
                      .WithMany()
                      .HasForeignKey(e => e.IdTurnoActual)
                      .IsRequired(false)
                      .OnDelete(DeleteBehavior.SetNull);
            });
        }
    }
}
