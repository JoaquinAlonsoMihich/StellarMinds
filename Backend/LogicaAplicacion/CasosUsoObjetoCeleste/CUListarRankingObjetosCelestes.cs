using CasosDeUso.DTOs.DTOsObjetoCeleste;
using CasosDeUso.InterfacesCasosDeUso.ICUObjetosCelestes;
using LogicaAplicacion.Mappers;
using LogicaNegocio.EntidadesNegocio;
using LogicaNegocio.InterfacesRepositorios;
using System.Collections.Generic;
using System.Linq;

namespace LogicaAplicacion.CasosUsoObjetoCeleste
{
    public class CUListarRankingObjetosCelestes : ICUListarRankingObjetosCelestes
    {
        private IRepositorioObservacion _repoObservacion;

        public CUListarRankingObjetosCelestes(IRepositorioObservacion repoObservacion)
        {
            _repoObservacion = repoObservacion;
        }

        public IEnumerable<DTORankingObjetoCeleste> Ejecutar()
        {
            List<Observacion> observaciones = _repoObservacion.ObtenerObservacionesConObjetoCeleste();

            List<DTORankingObjetoCeleste> ranking = new List<DTORankingObjetoCeleste>();

            var grupos = observaciones.GroupBy(o => o.ObjetoCeleste);

            foreach (var grupo in grupos)
            {
                ObjetoCeleste objetoCeleste = grupo.Key;

                int cantidadObservaciones = grupo.Count();

                DTORankingObjetoCeleste dto = MapperObjetoCeleste.ObjetoCelesteToDTORankingObjetoCeleste(objetoCeleste,cantidadObservaciones);

                ranking.Add(dto);
            }

            ranking = ranking.OrderByDescending(dto => dto.CantidadObservaciones).ToList();

            return ranking;
        }
    }
}