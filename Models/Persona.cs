namespace UaiDasSistemaUniversitario.Models;

public abstract class Persona
{
    public string Nombre { get; set; }
    public string Apellido { get; set; }
    public string Dni { get; set; }
    public string Email { get; set; }
    public string Telefono { get; set; }

    protected Persona(string nombre, string apellido, string dni, string email, string telefono)
    {
        Nombre = nombre;
        Apellido = apellido;
        Dni = dni;
        Email = email;
        Telefono = telefono;
    }
}

