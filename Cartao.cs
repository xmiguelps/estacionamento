using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace estacionamento
{
    public class Cartao : IPagamento
    {


        public double FinalizarPagamento(double preco)
        {
            Console.Write($"O preço a pagar é R${0.2 * preco:0.00}");
            return preco;
        }
    }
}