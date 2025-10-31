namespace UaiDasSistemaUniversitario.Models;

public class Materia
{
    public string Nombre { get; set; }
    public string Codigo { get; set; }
    public int CreditosAcademicos { get; set; }

    public Materia(string nombre, string codigo, int creditosAcademicos)
    {
        Nombre = nombre;
        Codigo = codigo;
        CreditosAcademicos = creditosAcademicos;
    }
}

