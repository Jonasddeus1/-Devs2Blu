using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Orientacao.objetos.Classes.InstrumentosMusicais
{
    internal class Piano : InstrumentoDeCorda
    {
        private const string SOM_PIANO = "PIM PIM PIM";
        public Piano(string nome, int numeroCordas) : base(nome, numeroCordas, SOM_PIANO)
        {
        }

        public override void Tocar()
        {
            base.Tocar();
        }
    }
}
