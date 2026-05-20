// See https://aka.ms/new-console-template for more information
Console.WriteLine("1 - Cadastrar usuário");
Console.WriteLine("2 - Listar usuários");
Console.WriteLine("3 - Excluir usuário");
Console.WriteLine("4 - Sair");
Console.Write("Escolha um: ");


string opcao = Console.ReadLine();

switch (opcao)
{
    case "1":
        Console.WriteLine("OK: Entrou na tela de Cadastro de Usuário.");
        break;
    case "2":
        Console.WriteLine("Exibindo a lista de usuários cadastrados.");
        break;
    case "3":
        Console.WriteLine(" Entrou na tela de Exclusão de Usuário.");
        break;
    case "4":
        Console.WriteLine("Saindo ");
        break;
    default:
        Console.WriteLine("Erro: Escolha um número de 1 a 4.");
        break;
}