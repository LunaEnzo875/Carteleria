using Core.IRepo;
using Core.Entidades;
using Dapper;

namespace Repositorio;

public class RepoActividades : Repo, IRepoActividades
{
    private readonly IAdo _ado;
    public RepoActividades(IAdo ado) : base(ado)
    {
        _ado = ado;
    }

    private static readonly string _actividades = "SELECT * FROM actividades";
    public IEnumerable<Actividades> GetActividad() => _conexion.Query<Actividades>(_actividades);

    private static readonly string _detalleActividad = "SELECT * FROM actividades WHERE id_actividad = @idActividad";
    public Actividades DetalleActividad(int idActividad) => _conexion.QueryFirstOrDefault<Actividades>(_detalleActividad, new { idActividad });

    private static readonly string _fechaActividad = "SELECT * FROM actividades WHERE fecha = @fecha";
    public Actividades FechaActividad(DateTime fecha) => _conexion.QueryFirstOrDefault<Actividades>(_fechaActividad, new { fecha });
}