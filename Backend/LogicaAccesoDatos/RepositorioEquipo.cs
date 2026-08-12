using LogicaNegocio.EntidadesNegocio;
using LogicaNegocio.Enums;
using ExcepcionesPropias;

namespace LogicaAccesoDatos
{
    public class RepositorioEquipo : IRepositorioEquipo
    {
        private ObligatorioContexto _contexto;

        public RepositorioEquipo(ObligatorioContexto contexto)
        {
            _contexto = contexto;
        }

        public void Add(Equipo item)
        {
            if (item == null)
                throw new DatosInvalidosException("El equipo no puede ser nulo");

            _contexto.Equipos.Add(item);
            _contexto.SaveChanges();
        }

        public List<Equipo> FindAll()
        {
            return _contexto.Equipos.ToList();
        }

        public Equipo FindById(int id)
        {
            Equipo? equipo = _contexto.Equipos.Find(id);

            if (equipo == null)
            {
                throw new NotFoundException("No se encontro el equipo");
            }

            return equipo;
        }

        public Telescopio FindTelescopioById(int id)
        {
            if (id <= 0)
                throw new DatosInvalidosException("El id no es correcto");

            Telescopio? telescopio = _contexto.Telescopios.Find(id);

            if (telescopio == null)
                throw new NotFoundException("No se encontro el telescopio");

            return telescopio;
        }

        public Montura FindMonturaById(int id)
        {
            if (id <= 0)
                throw new DatosInvalidosException("El id no es correcto");

            Montura? montura = _contexto.Monturas.Find(id);

            if (montura == null)
                throw new NotFoundException("No se encontro la montura");

            return montura;
        }

        public Camara FindCamaraById(int id)
        {
            if (id <= 0)
                throw new DatosInvalidosException("El id no es correcto");

            Camara camara = _contexto.Camaras.Find(id);

            if (camara == null)
                throw new NotFoundException("No se encontro la cámara");

            return camara;
        }

        public Ocular FindOcularById(int id)
        {
            if (id <= 0)
                throw new DatosInvalidosException("El id no es correcto");

            Ocular? ocular = _contexto.Oculares.Find(id);

            if (ocular == null)
                throw new NotFoundException("No se encontro el ocular");

            return ocular;
        }

        public void Update(Equipo equipo)
        {
            if (equipo == null)
                throw new DatosInvalidosException("El equipo no puede ser nulo");

            _contexto.Equipos.Update(equipo);
            _contexto.SaveChanges();
        }

        // Delete
        public bool EstaEnPrestamo(int id)
        {
            if (id <= 0)
            {
                throw new DatosInvalidosException("El id no es correcto");
            }

            bool estaEnPrestamo = _contexto.Prestamos
                .Where(p => p.Estado == EstadoPrestamo.EN_PRESTAMO)
                .Where(p => p.Equipos.Any(e => e.Id == id))
                .Any();

            return estaEnPrestamo;
        }

        public void Remove(int id)
        {
            if (id <= 0)
                throw new DatosInvalidosException("El id no es correcto");

            Equipo equipo = FindById(id);

            _contexto.Equipos.Remove(equipo);
            _contexto.SaveChanges();
        }

        public List<Telescopio> FindAllTelescopios()
        {
            return _contexto.Telescopios.ToList();
        }

        public List<Montura> FindAllMonturas()
        {
            return _contexto.Monturas.ToList();
        }

        public List<Camara> FindAllCamaras()
        {
            return _contexto.Camaras.ToList();
        }

        public List<Ocular> FindAllOculares()
        {
            return _contexto.Oculares.ToList();
        }


        //Editar Equipo

        public void UpdateTelescopio(Telescopio telescopio)
        {
            if (telescopio == null)
                throw new DatosInvalidosException("El telescopio no puede ser nulo");

            if (telescopio.Id <= 0)
                throw new DatosInvalidosException("El id no es correcto");

            bool existe = _contexto.Telescopios.Any(t => t.Id == telescopio.Id);

            if (!existe)
                throw new NotFoundException("No se encontro el telescopio");

            telescopio.Validar();

            _contexto.Telescopios.Update(telescopio);
            _contexto.SaveChanges();
        }

        public void UpdateMontura(Montura montura)
        {
            if (montura == null)
                throw new DatosInvalidosException("La montura no puede ser nula");

            if (montura.Id <= 0)
                throw new DatosInvalidosException("El id no es correcto");

            bool existe = _contexto.Monturas.Any(m => m.Id == montura.Id);

            if (!existe)
                throw new NotFoundException("No se encontro la montura");

            montura.Validar();

            _contexto.Monturas.Update(montura);
            _contexto.SaveChanges();
        }

        public void UpdateCamara(Camara camara)
        {
            if (camara == null)
                throw new DatosInvalidosException("La camara no puede ser nula");

            if (camara.Id <= 0)
                throw new DatosInvalidosException("El id no es correcto");

            bool existe = _contexto.Camaras.Any(c => c.Id == camara.Id);

            if (!existe)
                throw new NotFoundException("No se encontro la camara");

            camara.Validar();

            _contexto.Camaras.Update(camara);
            _contexto.SaveChanges();
        }

        public void UpdateOcular(Ocular ocular)
        {
            if (ocular == null)
                throw new DatosInvalidosException("El ocular no puede ser nulo");

            if (ocular.Id <= 0)
                throw new DatosInvalidosException("El id no es correcto");

            bool existe = _contexto.Oculares.Any(o => o.Id == ocular.Id);

            if (!existe)
                throw new NotFoundException("No se encontro el ocular");

            ocular.Validar();

            _contexto.Oculares.Update(ocular);
            _contexto.SaveChanges();
        }
        }
    }
