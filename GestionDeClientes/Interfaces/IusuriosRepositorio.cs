using GestionDeClientes.Models;

namespace GestionDeClientes.Interfaces;

public interface IUsuariosRepositorio
{
    List<Usuario> ObtenerUsuarios();
    Usuario? ObtenerUsuarioPorId(int id);
    void AgregarUsuario(Usuario usuario);
    void ActualizarUsuario(Usuario usuario);
    void EliminarUsuario(int id);

}

