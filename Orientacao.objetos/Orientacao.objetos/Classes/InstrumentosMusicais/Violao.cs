using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Orientacao.objetos.Classes.InstrumentosMusicais
{
    internal class Violao : InstrumentoDeCorda
    {
        private const string SOM_VIOLAO = "Blom Blom Blom";
        public Violao(string nome, int numeroCordas) : base(nome, numeroCordas,  SOM_VIOLAO)
        {
        }

        public override void Tocar()
        {
            base.Tocar();
        }
    }
}
