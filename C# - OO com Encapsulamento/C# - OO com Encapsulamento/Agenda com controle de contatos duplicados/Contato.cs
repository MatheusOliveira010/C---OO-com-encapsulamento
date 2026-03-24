public class Contato
{
    public string Nome { get; set; }
    public string NumTelefone { get; set; }

    public Contato(string nome, string telefone)
    {
        this.Nome = nome;
        this.NumTelefone = telefone;
    }
}