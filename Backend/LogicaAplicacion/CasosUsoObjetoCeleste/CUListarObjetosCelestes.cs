using CasosDeUso.DTOs.DTOsObjetoCeleste;
using CasosDeUso.InterfacesCasosDeUso.ICUObjetosCelestes;
using LogicaAplicacion.Mappers;
using LogicaNegocio.EntidadesNegocio;
using LogicaNegocio.InterfacesRepositorios;
using System.Collections.Generic;

namespace LogicaAplicacion.CasosUsoObjetoCeleste
{
    public class CUListarObjetosCelestes : ICUListarObjetosCelestes
    {
        private IRepositorioObjetoCeleste _repoObjetoCeleste;

        public CUListarObjetosCelestes(IRepositorioObjetoCeleste repoObjetoCeleste)
        {
            _repoObjetoCeleste = repoObjetoCeleste;
        }

        public IEnumerable<DTOListadoObjetoCeleste> Ejecutar()
        {
            List<ObjetoCeleste> objetosCelestes = _repoObjetoCeleste.FindAll();
            return MapperObjetoCeleste.ListObjetoCelesteToListDTOListadoObjetoCeleste(objetosCelestes);
        }
    }
}