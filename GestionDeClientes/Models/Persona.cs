namespace GestionDeClientes.Models;

public abstract class Persona
{
    private string _nombre = string.Empty;
    private string _apellido = string.Empty;

    public int Id { get; set; }
    
    public string Nombre 
    { 
        get => _nombre;
        set => _nombre = value ?? string.Empty;
    }
    
    public string Apellido 
    { 
        get => _apellido;
        set => _apellido = value ?? string.Empty;
    }
    
    public int Edad { get; set; }

    protected Persona() 
    {
        Id = 0;
        Nombre = string.Empty;
        Apellido = string.Empty;
        Edad = 0;
    }

    protected Persona(int id, string nombre, string apellido, int edad)
    {
        Id = id;
        Nombre = nombre;
        Apellido = apellido;
        Edad = edad;
    }

    public override string ToString()
    {
        return $"{Id} - {Nombre} {Apellido} - {Edad} años";
    }
}
