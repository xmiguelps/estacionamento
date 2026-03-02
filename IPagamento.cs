using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace estacionamento
{
    public interface IPagamento
    {
        public double FinalizarPagamento(double preco);
    }
}