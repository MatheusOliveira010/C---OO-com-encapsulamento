public class Avaliacao
{
    public string Aluno { get; set; }
    public double Nota { get; private set; }

    public Avaliacao(string aluno)
    {
        this.Aluno = aluno;
    }

    public void AtribuirNota(double nota)
    {
        if (nota > 10)
        {
            Console.WriteLine("Erro: A nota deve ser entre 0 e 10 !");
        } else
        {
            Console.WriteLine($"Aluno: {Aluno}");
            Console.WriteLine($"Nota atribuída: {nota}");    
        }
    }
}