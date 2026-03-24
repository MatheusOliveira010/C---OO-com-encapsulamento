public class Agenda
{
    public string Proprietario { get; set; }
    private readonly List<Contato> contatos;

    public Agenda(string proprietario)
    {
        this.Proprietario = proprietario;
        this.contatos = new List<Contato>();
    }

    public bool AdicionarContato(Contato contato)
    {
        if (contatos.Any(c => c.Nome == contato.Nome))
        {
            Console.WriteLine("Contato com esse nome já está na agenda.");
            return false;
        }
        contatos.Add(contato);
        return true;
    }

    public void ListarContatos()
    {
        Console.WriteLine("Agenda de: " + Proprietario);
        Console.WriteLine("Contatos:");
        foreach (var c in contatos)
        {
            Console.WriteLine("- " + c.Nome + " | " + c.NumTelefone);
        }
        Console.WriteLine("Total de contatos: " + QuantidadeDeContatos);
    }

    public int QuantidadeDeContatos 
    {
        get { return contatos.Count; }
    }
}