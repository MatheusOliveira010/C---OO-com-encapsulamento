public class Funcionario
{
    public string Nome { get; set; }
    private double salario;

    public Funcionario(string nome, double salarioInicial)
    {
        Nome = nome;
        salario = salarioInicial;
    }

    public void ReajustarSalario(double valor)
    {
        if (valor > salario)
        {
            salario = valor;
        } 
        else
        {
            Console.WriteLine($"Erro: O novo salário deve ser maior que o atual.");
        }
    }

    public double Salario
    {
        get { return salario; }
    }
}