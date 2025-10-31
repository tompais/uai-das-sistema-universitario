namespace UaiDasSistemaUniversitario.Models;

public class ImparticionMateria
{
    public Profesor Profesor { get; set; }
    public Materia Materia { get; set; }
    public Grupo Grupo { get; set; }
    public DateTime FechaAsignacion { get; set; }

    public ImparticionMateria(Profesor profesor, Materia materia, Grupo grupo, DateTime fechaAsignacion)
    {
        Profesor = profesor;
        Materia = materia;
        Grupo = grupo;
        FechaAsignacion = fechaAsignacion;
    }
}

