using Farmacia.Entities;

namespace Farmacia.Data.Infraestructure
{
    public interface IUsuario : IGeneric<Usuario>
    {
        Usuario Validar(string username, string contrasena);
    }
}
