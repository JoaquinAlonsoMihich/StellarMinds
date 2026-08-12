using CasosDeUso.DTOs.DTOsObjetoCeleste;
using LogicaNegocio.EntidadesNegocio;
using System.Collections.Generic;

namespace LogicaAplicacion.Mappers
{
    public class MapperObjetoCeleste
    {
        public static DTOListadoObjetoCeleste ObjetoCelesteToDTOListadoObjetoCeleste(ObjetoCeleste objetoCeleste)
        {
            DTOListadoObjetoCeleste dto = new DTOListadoObjetoCeleste()
            {
                Id = objetoCeleste.Id,
                Nombre = objetoCeleste.Nombre,
                Tipo = objetoCeleste.Tipo.ToString(),
                MagnitudAparente = objetoCeleste.MagnitudAparente
            };

            return dto;
        }

        public static IEnumerable<DTOListadoObjetoCeleste> ListObjetoCelesteToListDTOListadoObjetoCeleste(List<ObjetoCeleste> objetosCelestes)
        {
            List<DTOListadoObjetoCeleste> dtos = new List<DTOListadoObjetoCeleste>();

            foreach (ObjetoCeleste objetoCeleste in objetosCelestes)
            {
                dtos.Add(ObjetoCelesteToDTOListadoObjetoCeleste(objetoCeleste));
            }

            return dtos;
        }

        public static DTORankingObjetoCeleste ObjetoCelesteToDTORankingObjetoCeleste(ObjetoCeleste objetoCeleste, int cantidadObservaciones)
        {
            DTORankingObjetoCeleste dto = new DTORankingObjetoCeleste
            {
                Nombre = objetoCeleste.Nombre,
                Tipo = objetoCeleste.Tipo.ToString(),
                CantidadObservaciones = cantidadObservaciones
            };
            return dto;
        }
    }
}