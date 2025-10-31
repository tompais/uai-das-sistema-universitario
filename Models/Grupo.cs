namespace UaiDasSistemaUniversitario.Models;

public class Grupo
{
    public string Codigo { get; set; }
    public Materia Materia { get; set; }
    public int Cupo { get; set; }
    public string Horario { get; set; }
    public string Aula { get; set; }
    public List<Profesor> Profesores { get; set; }

    public Grupo(string codigo, Materia materia, int cupo, string horario, string aula)
    {
        Codigo = codigo;
        Materia = materia;
        Cupo = cupo;
        Horario = horario;
        Aula = aula;
        Profesores = new List<Profesor>();
    }
}

