using ExcepcionesPropias;
using LogicaNegocio.EntidadesNegocio;
using LogicaNegocio.InterfacesRepositorios;
using System;
using System.Collections.Generic;
using System.Linq;

namespace LogicaAccesoDatos
{
    public class RepositorioObjetoCeleste : IRepositorioObjetoCeleste
    {
        private ObligatorioContexto _contexto;

        public RepositorioObjetoCeleste(ObligatorioContexto contexto)
        {
            _contexto = contexto;
        }

        public void Add(ObjetoCeleste objetoCeleste)
        {
            if (objetoCeleste == null)
            {
                throw new DatosInvalidosException("El objeto celeste no puede ser nulo");
            }

            _contexto.ObjetosCelestes.Add(objetoCeleste);
            _contexto.SaveChanges();
        }

        public List<ObjetoCeleste> FindAll()
        {
            return _contexto.ObjetosCelestes.OrderBy(o => o.Nombre).ToList();
        }

        public ObjetoCeleste FindById(int id)
        {
            if (id <= 0)
            {
                throw new DatosInvalidosException("El objeto celeste no es valido");
            }

            ObjetoCeleste objetoCeleste = _contexto.ObjetosCelestes.Where(o => o.Id == id).SingleOrDefault();

            if (objetoCeleste == null)
            {
                throw new NotFoundException("No se encontro el objeto celeste");
            }

            return objetoCeleste;
        }
    }
}