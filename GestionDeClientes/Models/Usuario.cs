namespace GestionDeClientes.Models;

public class Usuario : Persona
{
    private string _email = string.Empty;
    public string Email 
    { 
        get => _email;
        set => _email = value ?? string.Empty;
    }

    public Usuario() : base() 
    {
        Email = string.Empty;
    }

    public Usuario(int id, string nombre, string apellido, int edad, string email)
        : base(id, nombre, apellido, edad)
    {
        Email = email;
    }

    public override string ToString()
    {
        return base.ToString() + $" - Email: {Email}";
    }
}