namespace DesafioEstacionamento.Models;

internal class Estacionamento
{
    public decimal PrecoInicial { get; private set; }
    public decimal PrecoPorHora { get; private set; }
    public List<string> Veiculos { get; private set; } = new List<string>();

    public Estacionamento(decimal precoInicial = 0, decimal precoPorHora = 0)
    {
        PrecoInicial = precoInicial;
        PrecoPorHora = precoPorHora;
    }

    public void AdicionarVeiculo()
    {
        Console.WriteLine($"Digite a placa do veículo para estacionar:");
        var placa = Console.ReadLine()?.ToUpper();

        if (placa is null) return;

        if (!ValidarVeiculo(placa))
        {
            return;
        }
        else
        {
            Veiculos.Add(placa);
            Console.WriteLine($"O veículo {placa} foi adicionado com sucesso!");
        } 
    }
    public void RemoverVeiculo() 
    {
        Console.WriteLine($"Digite a placa do veículo para remover:");
        var placa = Console.ReadLine()?.ToUpper();

        if (placa is null) return;

        if (!ValidarVeiculo(placa))
        {
            return;
        }
        else
        {
            Console.WriteLine("Digite a quantidade de horas que o veículo permaneceu estacionado:");
            var horas = Console.ReadLine();
            var valorTotal = PrecoInicial + PrecoPorHora * decimal.Parse(horas);

            Veiculos.Remove(placa);

            Console.WriteLine($"O veículo {placa} foi removido e o preço total foi de: R$ {valorTotal}");
        }
    }
    public void ListarVeiculos() 
    {
        if (Veiculos.Any())
        {
            Console.WriteLine("Os veículos estacionados são:");
            foreach (string veiculo in Veiculos)
            {
                Console.WriteLine(veiculo);
            }
        }
        else
        {
            Console.WriteLine("Não existem veículos estacionados no momento.");
        }
    }

    public bool ValidarVeiculo(string veiculo)
    {
        if (veiculo.Length < 8)
        {
            Console.WriteLine($"A placa do veículo não foi validade com sucesso.");
            return false;
        }
        return true;
    }
}
