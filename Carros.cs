using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace estacionamento
{
    public class Carro : Veiculos, IValorinicial
    {
        public override double ValorInicial => 12;
        public Carro(string placa, string marca, string modelo, int horas)
        {
            Placa = placa;
            Marca = marca;
            Modelo = modelo;
            Horas = horas;
        }
    }
}