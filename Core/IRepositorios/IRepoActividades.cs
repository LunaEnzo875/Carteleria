using Core.Entidades;

namespace Core.IRepo;

public interface IRepoActividades
{
    IEnumerable<Actividades> GetActividad();
    Actividades DetalleActividad(int idActividad);
    Actividades FechaActividad(DateTime fecha);
}