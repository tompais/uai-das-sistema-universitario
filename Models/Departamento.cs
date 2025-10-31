namespace UaiDasSistemaUniversitario.Models;

public class Departamento
{
    public string Nombre { get; set; }
    public string Codigo { get; set; }
    public List<Profesor> Profesores { get; set; }
    public List<Empleado> Empleados { get; set; }

    public Departamento(string nombre, string codigo)
    {
        Nombre = nombre;
        Codigo = codigo;
        Profesores = new List<Profesor>();
        Empleados = new List<Empleado>();
    }
}

