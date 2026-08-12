using ExcepcionesPropias;
using LogicaNegocio.EntidadesNegocio;
using LogicaNegocio.InterfacesRepositorios;
using Microsoft.EntityFrameworkCore;


namespace LogicaAccesoDatos
{
    public class RepositorioPrestamo : IRepositorioPrestamo
    {
        private ObligatorioContexto _contexto;
        public RepositorioPrestamo(ObligatorioContexto contexto)
        {
            _contexto = contexto;
        }

        public void Add(Prestamo prestamo)
        {
            if (prestamo == null)
                throw new DatosInvalidosException("El prestamo no puede ser nulo");

            //Valido y descuento
            prestamo.Validar();
            prestamo.DescontarDisponibilidadEquipos();

            _contexto.Prestamos.Add(prestamo);
            _contexto.SaveChanges();
        }

        public List<Prestamo> FindAll()
        {
            // Devuelvo prestamo y equipos
            return _contexto.Prestamos.Include(p => p.Usuario).Include(p => p.Equipos).ToList();
        }

        public Prestamo FindById(int id)
        {
            if (id <= 0)
                throw new DatosInvalidosException("Id incorrecto");

            // Busco prestamo con usuario y equipos
            Prestamo prestamo = _contexto.Prestamos.Include(p => p.Usuario).Include(p => p.Equipos).Where(p => p.Id == id).SingleOrDefault();

            if (prestamo == null)
            {
                throw new NotFoundException("No se encontro un prestamo con ese id");
            }

            return prestamo;
        }

        public void Update(Prestamo prestamo)
        {
            if (prestamo == null)
            {
                throw new DatosInvalidosException("El prestamo no puede ser nulo");
            }
            _contexto.Prestamos.Update(prestamo);
            _contexto.SaveChanges();
        }

        //Listado de prestamos para la baja
        public List<Prestamo> FindPrestamosEnPrestamoPorSocio(int usuarioId)
        {
            if (usuarioId <= 0)
                throw new DatosInvalidosException("Debe seleccionar un socio");

            return _contexto.Prestamos.Include(p => p.Usuario).Include(p => p.Equipos).Where(p => p.UsuarioId == usuarioId && p.Estado == LogicaNegocio.Enums.EstadoPrestamo.EN_PRESTAMO)
                .ToList();
        }

        //Listado socio mes anio fecha
        public List<Prestamo> FindPrestamosPorSocioMesAnio(int usuarioId, int mes, int anio)
        {
            if (usuarioId <= 0)
                throw new DatosInvalidosException("Socio invalido");

            if (mes < 1 || mes > 12)
                throw new DatosInvalidosException("El mes debe estar entre 1 y 12");

            if (anio <= 0)
                throw new DatosInvalidosException("Año invalido");

            return _contexto.Prestamos.Include(p => p.Usuario).Include(p => p.Equipos)
                .Where(p => p.UsuarioId == usuarioId && p.FechaInicio.Month == mes && p.FechaInicio.Year == anio)
                .ToList();
        }

        //FindByTelescopio
        public List<Usuario> FindSociosPorTelescopio(int telescopioId)
        {
            if(telescopioId <= 0)
                throw new DatosInvalidosException("El id del telescopio no es valido");

            List<Usuario> usuarios = _contexto.Prestamos.Include(p => p.Usuario).Include(p => p.Equipos).Where(p => p.Equipos.Any(e => e.Id == telescopioId)).Select(p => p.Usuario)
                .ToList();

            List<Usuario> sociosSinRepetir = usuarios.GroupBy(u => u.Id).Select(g => g.First()).OrderByDescending(u => u.NombreCompleto)
                .ToList();

            return sociosSinRepetir;
        }
    }
}