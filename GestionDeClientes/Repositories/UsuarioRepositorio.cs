using GestionDeClientes.Models;
using GestionDeClientes.Interfaces;
using GestionDeClientes.Data;

namespace GestionDeClientes.Repositories;
public class UsuarioRepositorio : IUsuariosRepositorio
{
    public List<Usuario> ObtenerUsuarios()
    {
        return Database.Usuarios;
    }

    public  Usuario ObtenerUsuarioPorId(int id)
    {
        return Database.Usuarios.FirstOrDefault(u => u.Id == id);
    }

    public void AgregarUsuario(Usuario usuario)
    {
        Database.Usuarios.Add(usuario);
    }

    public void ActualizarUsuario(Usuario usuario)
    {
        var usuarioExistente = ObtenerUsuarioPorId(usuario.Id);
        if (usuarioExistente != null)
        {
            usuarioExistente.Nombre = usuario.Nombre;
            usuarioExistente.Apellido = usuario.Apellido;
            usuarioExistente.Edad = usuario.Edad;
            usuarioExistente.Email = usuario.Email;
        }

    }

    public void EliminarUsuario(int id)
    {
        var usuario = ObtenerUsuarioPorId(id);
        if (usuario != null)
        {
            Database.Usuarios.Remove(usuario);
        }
    }
}

