using LogicaNegocio.EntidadesNegocio;
using LogicaNegocio.InterfacesRepositorios;

public interface IRepositorioEquipo : IRepository<Equipo>
{
    Equipo FindById(int id);
    void Update(Equipo equipo);
    void Remove(int id);

    bool EstaEnPrestamo(int id);

    List<Telescopio> FindAllTelescopios();
    List<Montura> FindAllMonturas();
    List<Camara> FindAllCamaras();
    List<Ocular> FindAllOculares();

    Telescopio FindTelescopioById(int id);
    Montura FindMonturaById(int id);
    Camara FindCamaraById(int id);
    Ocular FindOcularById(int id);

    void UpdateTelescopio(Telescopio telescopio);
    void UpdateMontura(Montura montura);
    void UpdateCamara(Camara camara);
    void UpdateOcular(Ocular ocular);

}