namespace UaiDasSistemaUniversitario.Models;

public class Alumno : Persona
{
    public string NumeroMatricula { get; set; }
    public DateTime FechaIngreso { get; set; }
    public List<Matricula> Matriculas { get; set; }
    public List<Examen> Examenes { get; set; }

    public Alumno(string nombre, string apellido, string dni, string email, string telefono, 
                  string numeroMatricula, DateTime fechaIngreso)
        : base(nombre, apellido, dni, email, telefono)
    {
        NumeroMatricula = numeroMatricula;
        FechaIngreso = fechaIngreso;
        Matriculas = new List<Matricula>();
        Examenes = new List<Examen>();
    }
}

