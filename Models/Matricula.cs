namespace UaiDasSistemaUniversitario.Models;

public class Matricula
{
    public Alumno Alumno { get; set; }
    public Materia Materia { get; set; }
    public Grupo Grupo { get; set; }
    public DateTime FechaMatricula { get; set; }

    public Matricula(Alumno alumno, Materia materia, Grupo grupo, DateTime fechaMatricula)
    {
        Alumno = alumno;
        Materia = materia;
        Grupo = grupo;
        FechaMatricula = fechaMatricula;
    }
}

