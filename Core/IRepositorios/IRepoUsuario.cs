using Core.Entidades;

namespace Core.IRepositorios;
    public interface IRepoUsuario
    {
    IEnumerable<Usuario> GetUsuarios();
    }