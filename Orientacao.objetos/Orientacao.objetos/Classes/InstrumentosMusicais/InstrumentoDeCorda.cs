using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Orientacao.objetos.Classes.InstrumentosMusicais
{
    internal class InstrumentoDeCorda : InstrumentoMusical
    {
        public int NumeroCordas { get; private set; }

        public InstrumentoDeCorda(string nome, int numeroCordas, string som = "Indefinido") : base(nome, som)
        {
            NumeroCordas = numeroCordas;
        }

        public override void Tocar()
        {
            base.Tocar();
            Console.WriteLine($"Cordas: {this.NumeroCordas}");
        }
    }
}
