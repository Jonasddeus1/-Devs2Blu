using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Orientacao.objetos.Classes.InstrumentosMusicais
{
    internal class Tambor : InstrumentoMusical
    {
        private const string SOM_TAMBOR = "BUM BUM BUM";
        public Tambor(string nome) : base(nome, SOM_TAMBOR)
        {
        }

        public override void Tocar()
        {
            base.Tocar();
        }
    }
}
