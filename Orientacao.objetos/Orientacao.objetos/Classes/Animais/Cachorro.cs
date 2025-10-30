using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Orientacao.objetos.Classes.Animais
{
    public class Cachorro : Animal
    {
        private const string SOM_CACHORRO = "AU-AU";
        public Cachorro(string nome, string nomeCientifico) : base(nome, nomeCientifico, SOM_CACHORRO)
        {
        }

        public override void EmitirSom(Animal animal)
        {
            base.EmitirSom(animal);
        }
    }
}
