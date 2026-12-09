using Microsoft.EntityFrameworkCore;
using Reunioes.Modelos;

namespace Reunioes.Contextos
{
    public class ReunioesDbContext : DbContext
    {
        public ReunioesDbContext(DbContextOptions<ReunioesDbContext> options)
            : base(options)
        {
        }

        public DbSet<Sala> Salas => Set<Sala>();
        public DbSet<Reserva> Reservas => Set<Reserva>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Sala>().ToTable("Salas");
            modelBuilder.Entity<Sala>().HasKey(sala => sala.Id);
            modelBuilder.Entity<Sala>().Property(sala => sala.Nome)
                .IsRequired()
                .HasMaxLength(120);
            modelBuilder.Entity<Sala>().Property(sala => sala.Andar).IsRequired();
            modelBuilder.Entity<Sala>().Property(sala => sala.QuantidadeAssentos).IsRequired();

            modelBuilder.Entity<Reserva>().ToTable("Reservas");
            modelBuilder.Entity<Reserva>().HasKey(reserva => reserva.Id);
            modelBuilder.Entity<Reserva>().Property(reserva => reserva.SalaId).IsRequired();
            modelBuilder.Entity<Reserva>().Property(reserva => reserva.HorarioInicio).IsRequired();
            modelBuilder.Entity<Reserva>().Property(reserva => reserva.HorarioFim).IsRequired();
            modelBuilder.Entity<Reserva>().Property(reserva => reserva.CriadaEm).IsRequired();
            modelBuilder.Entity<Reserva>().Property(reserva => reserva.Cancelada).IsRequired();

            modelBuilder.Entity<Reserva>()
                .HasOne(reserva => reserva.Sala)
                .WithMany(sala => sala.Reservas)
                .HasForeignKey(reserva => reserva.SalaId)
                .OnDelete(DeleteBehavior.Restrict);

            base.OnModelCreating(modelBuilder);
        }
    }
}
