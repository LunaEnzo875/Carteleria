using System.Data;

namespace Repositorio;

public interface IAdo
{
    IDbConnection GetDbConnection();
}