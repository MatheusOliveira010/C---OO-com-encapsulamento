public class ContaBancaria
{
    public string Titular { get; set; }
    private double saldo;

    public ContaBancaria(string titular, double saldoInicial)
    {
        Titular = titular;
        saldo = saldoInicial;
    }

    public void Sacar(double valor)
    {
        SegurancaConta seguranca = new SegurancaConta();
        if (seguranca.ValidarSaque(valor))
        {
            saldo -= valor;
            Console.WriteLine("Saque realizado com sucesso.");
        }
        else
        {
            Console.WriteLine("Saque negado pela política de segurança.");
        }
    }

    public double Saldo
    {
        get { return saldo; }
    }
}

internal class SegurancaConta
{
    public bool ValidarSaque(double valor)
    {
        return valor <= 1000;
    }
}