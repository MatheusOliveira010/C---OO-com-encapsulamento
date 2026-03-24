public class Estudante
{
    private readonly object get;

    public string Nome { get; set; }
    public double Nota1 { get; set; }
    public double Nota2 { get; set; }

    public Estudante(string nome)
    {
        this.Nome = nome;
    }

    public double Media
    {
        get { return (Nota1 + Nota2) / 2; }
    }

    public string Situacao
    {
        get
            {
                return Media >= 6.0 ? "Aprovado" : "Reprovado";
            }
    }
}