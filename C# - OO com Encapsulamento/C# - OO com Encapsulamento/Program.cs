/*
Produto item1 = new Produto ("Teclado", "Modelo compacto e silencioso, perfeito para produtividade diária", 80.00m, 15, "Imagem");

Console.WriteLine(@$"Dados do item 1: 
Nome: {item1.Nome};
Descricao: {item1.Descricao};
Preco: {item1.Preco};
Estoque: {item1.Estoque}.
");

Console.WriteLine($"Imagem: {item1.Imagem}");
item1.Imagem = "Nova Imagem";
Console.WriteLine($"Imagem: {item1.Imagem}");

---------------------------------------------------------------------------------------------------------------------------------

Veiculo veiculo = new Veiculo("ERM-8709");
veiculo.AtualizarVelocidade(100);

Console.WriteLine("Veículo: " + veiculo.Placa);
Console.WriteLine("Velocidade atual: " + veiculo.VelocidadeAtual + " km/h");

----------------------------------------------------------------------------------------------------------------------------------

Avaliacao avaliacao = new Avaliacao("Matheus");
avaliacao.AtribuirNota(12);
avaliacao.AtribuirNota(6.5);

------------------------------------------------------------------------------------------------------------------------------------

Paciente paciente = new Paciente("Matheus", 24);
HistoricoMedico historico = new HistoricoMedico("CGT-879");
historico.ExibirCodigo();

--------------------------------------------------------------------------------------------------------------------------------------------

Funcionario f = new Funcionario("Matheus Oliveira", 6000);
f.ReajustarSalario(3500);
f.ReajustarSalario(7350);

Console.WriteLine("Funcionário: " + f.Nome);
Console.WriteLine("Salário atual: R$ " + f.Salario.ToString("F2"));

------------------------------------------------------------------------------------------------------------------------------------

Projeto projeto = new Projeto("Sistema de Inventário");
projeto.AdicionarTarefa("Criar tela de login");
projeto.AdicionarTarefa("Implementar banco de dados");
projeto.AdicionarTarefa("Teste");
projeto.ExibirTarefas();

-------------------------------------------------------------------------------------------------------------------------------------

ContaBancaria conta = new ContaBancaria("Matheus Oliveira", 5980);
conta.Sacar(1500);
conta.Sacar(800);
conta.Sacar(1200);
Console.WriteLine("Saldo atual: R$ " + conta.Saldo.ToString("F2"));

-------------------------------------------------------------------------------------------------------------------------------------

Agenda agenda = new Agenda("Matheus Oliveira");
agenda.AdicionarContato(new Contato("Otavio Silva", "15998635278"));
agenda.AdicionarContato(new Contato("Otavio Silva", "15998635278"));
agenda.AdicionarContato(new Contato("João", "18775635241"));
agenda.ListarContatos();

------------------------------------------------------------------------------------------------------------------------------------

Estudante estudante = new Estudante("Matheus Oliveira");
estudante.Nota1 = 8;
estudante.Nota2 = 5;

Console.WriteLine("Estudante: " + estudante.Nome);
Console.WriteLine("Média: " + estudante.Media.ToString("F2"));
Console.WriteLine("Situação: " + estudante.Situacao);

-------------------------------------------------------------------------------------------------------------------------------------

Curso curso = new Curso("Engenharia de Computação", 5);
curso.Matricular(new Estudante("Matheus Oliveira"));
curso.Matricular(new Estudante("João Silva"));
curso.Matricular(new Estudante("Maria Santos"));
curso.Matricular(new Estudante("Ana Costa"));
curso.Matricular(new Estudante("Carlos Pereira"));
curso.Matricular(new Estudante("Lucas Almeida"));
curso.ListarMatriculados();

-------------------------------------------------------------------------------------------------------------------------------------

Hospede hospede = new Hospede("Matheus Oliveira");
Quarto quarto = new Quarto(65);
quarto.ValorDiaria = 365;

Reserva reserva = new Reserva(hospede, quarto, 3);

Console.WriteLine("Reserva para: " + reserva.Hospede.Nome);
Console.WriteLine("Quarto: " + reserva.Quarto.Numero);
Console.WriteLine("Valor total: R$ " + reserva.ValorTotal.ToString("F2")); 
*/