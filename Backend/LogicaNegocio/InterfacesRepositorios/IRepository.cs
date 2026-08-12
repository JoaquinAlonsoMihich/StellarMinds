using System;
using System.Collections.Generic;
using System.Text;

namespace LogicaNegocio.InterfacesRepositorios
{
    public interface IRepository<T>
    {
        void Add(T item);
        List<T> FindAll();
    }
}
