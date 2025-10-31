namespace UaiDasSistemaUniversitario.Models;

public class Facultad
{
    public string Nombre { get; set; }
    public string Codigo { get; set; }
    public List<Departamento> Departamentos { get; set; }

    public Facultad(string nombre, string codigo)
    {
        Nombre = nombre;
        Codigo = codigo;
        Departamentos = new List<Departamento>();
    }
}

