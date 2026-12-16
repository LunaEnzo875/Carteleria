using MySqlConnector;
using System.Data;

namespace Repositorio;

public class Ado : IAdo
{
    private readonly string _conexion;
    public Ado(string conexion) => _conexion = conexion;
    public IDbConnection GetDbConnection() => new MySqlConnection(_conexion);
}