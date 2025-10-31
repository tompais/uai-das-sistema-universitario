namespace UaiDasSistemaUniversitario.Models;

public class Profesor : Persona
{
    public string NumeroEmpleado { get; set; }
    public TipoProfesor Tipo { get; set; }
    public Departamento Departamento { get; set; }
    public List<ImparticionMateria> MateriasImpartidas { get; set; }

    public Profesor(string nombre, string apellido, string dni, string email, string telefono,
                    string numeroEmpleado, TipoProfesor tipo, Departamento departamento)
        : base(nombre, apellido, dni, email, telefono)
    {
        NumeroEmpleado = numeroEmpleado;
        Tipo = tipo;
        Departamento = departamento;
        MateriasImpartidas = new List<ImparticionMateria>();
    }
}

