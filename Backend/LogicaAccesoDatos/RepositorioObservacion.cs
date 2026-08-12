using LogicaNegocio.EntidadesNegocio;
using LogicaNegocio.InterfacesRepositorios;
using System;
using Microsoft.EntityFrameworkCore;
using ExcepcionesPropias;

namespace LogicaAccesoDatos
{
    public class RepositorioObservacion : IRepositorioObservacion
    {
        private ObligatorioContexto _contexto;

        public RepositorioObservacion(ObligatorioContexto contexto)
        {
            _contexto = contexto;
        }

        public void Add(Observacion observacion)
        {
            // Validamos que no sea nula
            if (observacion == null)
            {
                throw new DatosInvalidosException("La observación no puede ser nula");
            }

            // Agregamos a contexto y guardamos
            _contexto.Observaciones.Add(observacion);
            _contexto.SaveChanges();
        }

        // Metodo FindAll
        public List<Observacion> FindAll()
        {
            return _contexto.Observaciones.ToList();
        }

        //metodo para el ranking de OBSERVACIONES de los objetos celestes
        public List<Observacion> ObtenerObservacionesConObjetoCeleste()
        {
            return _contexto.Observaciones.Include(o => o.ObjetoCeleste).ToList();
        }
    }
}