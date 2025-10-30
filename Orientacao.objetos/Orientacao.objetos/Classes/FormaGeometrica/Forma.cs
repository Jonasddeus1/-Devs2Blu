using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Orientacao.objetos.Classes.FormaGeometrica
{
    internal abstract class Forma
    {
        internal protected double Perimetro { get; set; }

        public Forma(double perimetro)
        {
            Perimetro = perimetro;
        }
        public abstract void CalcularPerimetro();
    }
}
