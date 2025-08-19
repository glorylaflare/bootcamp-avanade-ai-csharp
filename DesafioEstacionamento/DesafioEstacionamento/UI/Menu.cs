using DesafioEstacionamento.Models;

namespace DesafioEstacionamento.UI;

public class Menu
{
    public static void BoasVindas()
    {
        decimal precoInicial = 0;
        decimal precoPorHora = 0;

        Console.WriteLine("Seja bem vindo ao sistema de estacionamento!\nDigite o preço inicial:");
        var value = Console.ReadLine();
        precoInicial = VerificaSeExisteApenasNumero(value);

        Console.WriteLine("Agora digite o preço por hora:");
        value = Console.ReadLine();
        precoPorHora = VerificaSeExisteApenasNumero(value);

        var estacionamento = new Estacionamento(precoInicial, precoPorHora);

        MenuPrincipal(estacionamento);
    }

    private static void MenuPrincipal(Estacionamento estacionamento)
    {
        Console.Clear();
        var continar = true;

        while (continar)
        {
            MostrarOpcoes();
            var opcao = Console.ReadLine();

            if (!int.TryParse(opcao, out int result))
            {
                Console.WriteLine("Digite uma opção válida que contenha apenas números.");
            }

            switch (result)
            {
                case 1:
                    estacionamento.AdicionarVeiculo();
                    break;
                case 2:
                    estacionamento.RemoverVeiculo();
                    break;
                case 3:
                    estacionamento.ListarVeiculos();
                    break;
                case 4:
                    continar = false;
                    break;
                default:
                    Console.WriteLine("Opção Inválida!");
                    break;
            }
        }

        Console.Write("Saindo");
        for (int i = 0; i < 5; i++)
        {
            Thread.Sleep(500);
            Console.Write(".");
        }
        Console.WriteLine();
        Console.WriteLine("O programa se encerrou!");
    }

    private static void MostrarOpcoes()
    {
        Console.WriteLine("Digite a sua Opção:");
        Console.WriteLine("1 - Cadastrar veículo");
        Console.WriteLine("2 - Remover veículo");
        Console.WriteLine("3 - Listar veículos");
        Console.WriteLine("4 - Encerrar");
    }

    private static decimal VerificaSeExisteApenasNumero(string value)
    {
        while (!decimal.TryParse(value, out decimal result))
        {
            Console.WriteLine("Digite uma opção válida que contenha apenas números:");
            value = Console.ReadLine();
        }
        return decimal.Parse(value);
    }
}
