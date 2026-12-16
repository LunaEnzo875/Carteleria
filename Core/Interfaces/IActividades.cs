using Core.Entidades;
using Core.Dto;

namespace Core.Interfaces;
    public interface Iactividades
    {
        public IEnumerable<Actividades> GetActividades();
        public DtoActividades DetalleActividad(int idActividad);
    }