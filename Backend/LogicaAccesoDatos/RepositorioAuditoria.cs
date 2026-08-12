using ExcepcionesPropias;
using LogicaNegocio.EntidadesNegocio;
using LogicaNegocio.InterfacesRepositorios;
using System;
using System.Collections.Generic;
using System.Linq;

namespace LogicaAccesoDatos
{
    public class RepositorioAuditoria : IRepositorioAuditoria
    {
        private ObligatorioContexto _contexto;

        public RepositorioAuditoria(ObligatorioContexto contexto)
        {
            _contexto = contexto;
        }

        public void Add(Auditoria auditoria)
        {
            if (auditoria == null)
                throw new DatosInvalidosException("La auditoría no puede ser nula");

            _contexto.Auditorias.Add(auditoria);
            _contexto.SaveChanges();
        }

        public List<Auditoria> FindAll()
        {
            return _contexto.Auditorias.OrderByDescending(a => a.Fecha)
                .ToList();
        }

        public List<Auditoria> FindByPrestamo(int prestamoId)
        {
            if (prestamoId <= 0)
                throw new DatosInvalidosException("El préstamo no es válido");

            return _contexto.Auditorias.Where(a => a.PrestamoId == prestamoId).OrderBy(a => a.Fecha)
                .ToList();
        }

        public List<Auditoria> FindByUsuario(int usuarioId)
        {
            if (usuarioId <= 0)
                throw new DatosInvalidosException("El usuario no es válido");

            return _contexto.Auditorias.Where(a => a.UsuarioId == usuarioId).OrderByDescending(a => a.Fecha)
                .ToList();
        }

        public List<Auditoria> FindByCoordinador(int coordinadorId)
        {
            if (coordinadorId <= 0)
                throw new DatosInvalidosException("El coordinador no es válido");

            return _contexto.Auditorias.Where(a => a.UsuarioId == coordinadorId).OrderByDescending(a => a.Fecha)
                .ToList();
        }
    }
}