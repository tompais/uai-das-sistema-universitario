namespace UaiDasSistemaUniversitario.Models;

public class Universidad
{
    public string Nombre { get; set; }
    public string Direccion { get; set; }
    public List<Facultad> Facultades { get; set; }

    public Universidad(string nombre, string direccion)
    {
        Nombre = nombre;
        Direccion = direccion;
        Facultades = new List<Facultad>();
    }
}

