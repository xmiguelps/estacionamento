using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace estacionamento
{
    public class Pix : IPagamento
    {
        public double FinalizarPagamento(double preco)
        {
            Random random = new Random();
            string caracteres = "abcdefghijklmnopqrstuvwxyz123456789";
            string chave = "";
            int tamanho = 31;
            for (int i = 0; i < tamanho; i++)
            {
                int index = random.Next(caracteres.Length);
                chave += caracteres[index];
            }
            Console.Write($"Sua chave pix é {chave} e o preço é R${preco:0.00}");
            return preco;
        }
    }
}