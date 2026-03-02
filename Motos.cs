using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace estacionamento
{
    public class Moto : Veiculos
    {
        public override double ValorInicial => 7;

        public Moto(string placa, string marca, string modelo, int horas)
        {
            Placa = placa;
            Marca = marca;
            Modelo = modelo;
            Horas = horas;
        }
    }
}