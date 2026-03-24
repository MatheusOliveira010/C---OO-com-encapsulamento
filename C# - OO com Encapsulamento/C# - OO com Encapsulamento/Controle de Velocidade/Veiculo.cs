public class Veiculo
{
    public string Placa { get; set; }
    private double velocidadeatual;

    public Veiculo(string placa)
    {
        this.Placa = placa;
    }

    public void AtualizarVelocidade(double novaVelocidade)
    {
        velocidadeatual = novaVelocidade;
    }

    public double VelocidadeAtual
    {
        get { return velocidadeatual; }
    }
}