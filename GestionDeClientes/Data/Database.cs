
using GestionDeClientes.Models;

namespace GestionDeClientes.Data;

public static class Database 
{
    private static List<Usuario> _usuarios = new List<Usuario>();
    public static List<Usuario> Usuarios 
    { 
        get { return _usuarios; }
        set { _usuarios = value ?? new List<Usuario>(); }
    }
}