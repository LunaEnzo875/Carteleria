using Core.interface;

namespace Repositorio;
public class Repo
{
    protected IDbConnection _conexion;
     public Repo(IAdo _ado) => _conexion = _ado.GetDbConnection();
}