// See https://aka.ms/new-console-template for more information

using estacionamento.Models;


Console.WriteLine("----- Sistema de estacionamento.2026 -----");
Console.WriteLine("Digite o preço inicial: ");
decimal precoInicial = Convert.ToInt32(Console.ReadLine());
Console.WriteLine("Digite o preço por hora: ");
decimal precoPorHora = Convert.ToInt32(Console.ReadLine());



Estacionamento parkOne = new Estacionamento(precoInicial, precoPorHora, new List<string>());
int seletor = 0;

while (seletor != 4)
{
    Console.WriteLine("-------------- MENU --------------");
    Console.WriteLine("1 - Cadastrar veículo");
    Console.WriteLine("2 - Remover veículo");
    Console.WriteLine("3 - Listar veículos");
    Console.WriteLine("4 - Encerrar");
    Console.WriteLine("----------------------------------");
    seletor = Convert.ToInt32(Console.ReadLine());
    string veiculo;
    decimal tempoEstacionado;

    switch (seletor)
    {
        case 1:
            Console.WriteLine("Digite a placa do veículo: ");
            veiculo = Console.ReadLine()!;
            parkOne.AdicionarVeiculo(veiculo);
            break;
        case 2:
            Console.WriteLine("Digite a placa do veículo que deseja fazer a retirada: ");
            veiculo = Console.ReadLine()!;
            Console.WriteLine("Quanto tempo ficou estacioando: ");
            tempoEstacionado = Convert.ToDecimal(Console.ReadLine());
            parkOne.RemoverVeiculo(veiculo, tempoEstacionado);
            break;
        case 3:
            parkOne.ListarVeiculos();
            break;
        case 4:
            Console.WriteLine("Finalizando sessão.");
            break;
    }





}