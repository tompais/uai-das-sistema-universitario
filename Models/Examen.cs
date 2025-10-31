namespace UaiDasSistemaUniversitario.Models;

public class Examen
{
    public Alumno Alumno { get; set; }
    public Materia Materia { get; set; }
    public double Nota { get; set; }
    public DateTime Fecha { get; set; }
    public string Convocatoria { get; set; }

    public Examen(Alumno alumno, Materia materia, double nota, DateTime fecha, string convocatoria)
    {
        Alumno = alumno;
        Materia = materia;
        Nota = nota;
        Fecha = fecha;
        Convocatoria = convocatoria;
    }
}

