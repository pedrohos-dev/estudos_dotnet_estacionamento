using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace estacionamento.Models
{
    public class Estacionamento
    {
        private decimal precoInicial { get; set; }
        private decimal precoPorHora { get; set; }
        List<string> veiculosEstacionados;

        public Estacionamento(decimal precoInicial, decimal precoPorHora, List<string> veiculosEstacionados)
        {
            this.precoInicial = precoInicial;
            this.precoPorHora = precoPorHora;
            this.veiculosEstacionados = veiculosEstacionados;
        }


        public void AdicionarVeiculo(string veiculo)
        {
            bool tamanhoValido = veiculo.Length == 8;
            do
            {
                if (tamanhoValido)
                {
                    veiculosEstacionados.Add(veiculo);
                    Console.WriteLine("Veículo estacionado com sucesso.");
                }
                else
                {
                    Console.WriteLine("Placa inválida.");
                    break;
                }
            }
            while (!tamanhoValido);

        }
        public void RemoverVeiculo(string veiculo, decimal tempoEstacionado)
        {
            bool estaEstacionado = veiculosEstacionados.Contains(veiculo);
            string? saida = "0";
            do
            {
                estaEstacionado = veiculosEstacionados.Contains(veiculo);
                if (estaEstacionado)
                {

                    decimal precoTotal = this.precoInicial + tempoEstacionado * this.precoPorHora;
                    Console.WriteLine($"Nota Fiscal:\n Tempo = {tempoEstacionado}\n Preco Total = {precoTotal}");
                    veiculosEstacionados.Remove(veiculo);
                    Console.WriteLine("Veículo removido com sucesso");
                }
                else
                {
                    Console.WriteLine("Veículo não está estacionado ou Placa inválida. Digite novamente ou 0 para sair");
                    saida = Console.ReadLine();
                    veiculo = saida!;
                }
            } while (!estaEstacionado && saida != "0");


        }
        public void ListarVeiculos()
        {
            int posicao = 1;
            Console.WriteLine("----- Veículos estacionados: -----");
            foreach (string veiculo in veiculosEstacionados)
            {
                if (veiculosEstacionados.Count > 0)
                {
                    Console.WriteLine($"{posicao}- {veiculo}");
                    posicao++;
                }
                else
                {
                    Console.WriteLine("Não há veículos estacionados.");
                }
            }
            Console.WriteLine("----------------------------------");

        }
    }
}