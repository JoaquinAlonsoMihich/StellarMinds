using Microsoft.EntityFrameworkCore;
using LogicaNegocio.EntidadesNegocio;

namespace LogicaAccesoDatos
{
    public class ObligatorioContexto : DbContext
    {
        public ObligatorioContexto(DbContextOptions<ObligatorioContexto> options)
            : base(options)
        {
        }

        public DbSet<Usuario> Usuarios { get; set; }
        public DbSet<Prestamo> Prestamos { get; set; }
        public DbSet<Observacion> Observaciones { get; set; }
        public DbSet<ObjetoCeleste> ObjetosCelestes { get; set; }
        public DbSet<Auditoria> Auditorias { get; set; }

        public DbSet<Equipo> Equipos { get; set; }
        public DbSet<Telescopio> Telescopios { get; set; }
        public DbSet<Montura> Monturas { get; set; }
        public DbSet<Camara> Camaras { get; set; }
        public DbSet<Ocular> Oculares { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
        }
    }
}