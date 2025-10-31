namespace UaiDasSistemaUniversitario.Models;

public class Empleado : Persona
{
    public string NumeroEmpleado { get; set; }
    public CategoriaEmpleado Categoria { get; set; }
    public Empleado? Superior { get; set; }
    public List<Departamento> DepartamentosAsignados { get; set; }
    public List<Empleado> Subordinados { get; set; }

    public Empleado(string nombre, string apellido, string dni, string email, string telefono,
                    string numeroEmpleado, CategoriaEmpleado categoria, Empleado? superior = null)
        : base(nombre, apellido, dni, email, telefono)
    {
        NumeroEmpleado = numeroEmpleado;
        Categoria = categoria;
        Superior = superior;
        DepartamentosAsignados = new List<Departamento>();
        Subordinados = new List<Empleado>();
    }
}

