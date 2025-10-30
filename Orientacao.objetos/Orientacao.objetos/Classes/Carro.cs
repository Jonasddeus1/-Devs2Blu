using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Orientacao.objetos.Classes
{
    public class Carro
    {



        private static int _ID = 1;
        public int ID { get; set; }
        public string Marca { get; set; }
        public string Modelo { get; set; }
        public string Cor { get; set; }
        public int Ano { get; set; }

        public Carro(string marca, string modelo, string cor, int ano)
        {
            ID = _ID;
            Marca = marca;
            Modelo = modelo;
            Cor = cor;
            Ano = ano;

            _ID++;
        }

        public void Acelerar()
        {
            Console.WriteLine($"{Modelo}: Vrumm!");
        }

        public void Acelerar(int pedal)
        {
            if (pedal <= 5)
            {
                Console.WriteLine($"{Modelo}: Vrum!");
            }
            else if (pedal <= 100)
            {
                Acelerar();
            }
            else
            {
                Console.WriteLine($"{Modelo}: VRUUUUUUUMMMMM!!!");
            }
        }
    }
}
