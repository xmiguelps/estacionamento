using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace estacionamento
{
    public class Dinheiro : IPagamento
    {
        public double FinalizarPagamento(double preco)
        {
            Console.Write("Insira o pagamento em dinheiro: ");
            double recebido = double.Parse(Console.ReadLine());
            while (recebido < preco)
            {
                Console.Write("Digite um valor que condiz com o preço: ");
                recebido = double.Parse(Console.ReadLine());
            }
            double troco = preco - recebido;
            Console.Write($"Seu troco é de R${troco:0.00}");
            return troco;
        }
    }
}