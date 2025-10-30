using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Orientacao.objetos.Classes.Animais
{
    public class Animal
    {
        public const string SOM_PADRAO = "PUFF";
        public string Nome { get; private set; }
        public string NomeCientifico { get; private set; }
        public string Som { get; private set; }

        public Animal(string nome, string nomeCientifico, string som = SOM_PADRAO)
        {
            Nome = nome;
            NomeCientifico = nomeCientifico;
            Som = som;
        }

        public void Movimentar(int velocidade)
        {
            if (velocidade <= 20 && velocidade > 0)
            {
                Console.WriteLine($"{Nome} está se movimentando lentamente!");
            }
            else if (velocidade <= 50)
            {
                Console.WriteLine($"{Nome} está se movimentando normalmente!");
            }
            else if (velocidade > 50)
            {
                Console.WriteLine($"{Nome} está se movimentando rapidamente!");
            }
            else
            {
                Console.WriteLine($"{Nome} está se movimentando para trás!");
            }
        }

        public void ExibirInformacoesAnimal()
        {
            Console.WriteLine($"Nome: {Nome}");
            Console.WriteLine($"Nome Científico: {NomeCientifico}");
            EmitirSom(this);
        }

        public virtual void EmitirSom(Animal animal)
        {
            Console.WriteLine($"Som: {Som}");
        }
    }
}
