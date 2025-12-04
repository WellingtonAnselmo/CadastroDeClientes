using CadastroDeClientes.Entidades;
using CadastroDeClientes.Servicos;
using CadastroDeClientes.Validadores;

Console.WriteLine("\n *** CADASTRO DE CLIENTES *** \n");

//CRIANDO UM OBJETO DA CLASSE CLIENTE
var cliente = new Cliente();

//preenchendo os dados do cliente
Console.Write("INFORME O NOME DO CLIENTE...:");
cliente.Nome = Console.ReadLine() ?? string.Empty;
Console.Write("INFORME A SUA DATA DE NASCIMENTO..:");
cliente.DataNascimento = DateTime.Parse(Console.ReadLine() ?? string.Empty);
Console.Write("INFORME O CONTATO DO CLIENTE..:");
cliente.Telefone = Console.ReadLine() ?? string.Empty;
Console.Write("INFORME O CPF DO CLIENTE..:");
cliente.Cpf = Console.ReadLine() ?? string.Empty;
Console.Write("INFORME O Email DO CLIENTE: ");
cliente.Email = Console.ReadLine() ?? string.Empty;

//criando um objeto da classe de validação
var Validador = new ValidadorCliente();

//executar as validações no objeto cliente
var resultado = Validador.Validate(cliente);

//verificar se todos os campos estão corretos
if (resultado.IsValid)
{
    //criar um objeto da classe de serviço
    var servico = new ServicoCliente();

    servico.ExportarDados(cliente);

    //imprimindo os dados do cliente
    Console.WriteLine("\n Dados do cliente gravados com sucesso!");
    Console.WriteLine($"\tNOME.................{cliente.Nome}");
    Console.WriteLine($"\tID...................{cliente.ID}");
    Console.WriteLine($"\tDATA DE NASC.........{cliente.DataNascimento.ToString("dd/MM/yy")}");
    Console.WriteLine($"\tTELEFONE.............{cliente.Telefone}");
    Console.WriteLine($"\tCPF..................{cliente.Cpf}");
    Console.WriteLine($"\tEMAIL................{cliente.Email}");
    Console.WriteLine($"\tDATA CADASTRO........{cliente.DataHoraCadastro.ToString("dd/MM/yy HH:mm")}");
}
else {
    Console.WriteLine("\nOCORRERAM ERROS DE PREENCHIMENTO:");
    foreach (var item in resultado.Errors)
    {
        Console.WriteLine($"\t Erro: {item.ErrorMessage}");

    }
}

//pausar o prompt
Console.ReadKey();
