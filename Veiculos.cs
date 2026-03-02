using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Threading.Tasks;

namespace estacionamento
{
    public abstract class Veiculos : IValorinicial
    {
        public string Placa;
        public string Marca;
        public string Modelo;
        public int Horas;
        public double ValorMutuo = 3;
        public virtual double ValorInicial {get;}

        public double CalcularPreco()
        {
            return (Horas - 1 ) * ValorMutuo + ValorInicial;  
        } 
    }
}