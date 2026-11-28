using Microsoft.EntityFrameworkCore;
using Turnero.Entidades;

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
            });

            modelBuilder.Entity<Turno>(entity =>
            {
                entity.ToTable("Turnos");
                entity.HasKey(t => t.IdTurno);

                entity.Property(t => t.NumeroTurno)
                      .IsRequired()
                      .HasMaxLength(20);

                entity.Property(t => t.Estado)
                      .HasConversion<string>()
                      .HasMaxLength(20)
                      .IsRequired();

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
