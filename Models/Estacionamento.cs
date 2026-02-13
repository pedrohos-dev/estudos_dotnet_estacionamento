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
            string saidaOuPlacaInvalida = "0";
            do
            {
                tamanhoValido = veiculo.Length == 8;
                if (tamanhoValido && !veiculosEstacionados.Contains(veiculo))
                {
                    veiculosEstacionados.Add(veiculo);
                    Console.WriteLine("Veículo estacionado com sucesso.");
                }
                else
                {
                    Console.WriteLine("Placa inválida. Digite novamente ou 0 para sair");
                    saidaOuPlacaInvalida = Console.ReadLine()!;
                    veiculo = saidaOuPlacaInvalida;
                }
            }
            while (!tamanhoValido && saidaOuPlacaInvalida != "0");

        }
        public void RemoverVeiculo(string veiculo, decimal tempoEstacionado)
        {
            bool estaEstacionado = veiculosEstacionados.Contains(veiculo);
            string? saidaOuPlacaInvalida = "0";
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
                    saidaOuPlacaInvalida = Console.ReadLine();
                    veiculo = saidaOuPlacaInvalida!;
                }
            } while (!estaEstacionado && saidaOuPlacaInvalida != "0");


        }
        public void ListarVeiculos()
        {
            int posicao = 1;
            Console.WriteLine("----- Veículos estacionados: -----");
            if (veiculosEstacionados.Count > 0)
            {
                foreach (string veiculo in veiculosEstacionados)
                {
                    Console.WriteLine($"{posicao}- {veiculo}");
                    posicao++;

                }
            }
            else
            {
                Console.WriteLine("Não há veículos estacionados.");
            }
            Console.WriteLine("----------------------------------");

        }
    }
}