using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Orientacao.objetos.Classes.Animais
{
    public class Gato : Animal
    {
        private const string SOM_GATO = "MIAU";
        public Gato(string nome, string nomeCientifico) : base(nome, nomeCientifico, SOM_GATO)
        {
        }

        public override void EmitirSom(Animal animal)
        {
            base.EmitirSom(animal);
        }
    }
}
