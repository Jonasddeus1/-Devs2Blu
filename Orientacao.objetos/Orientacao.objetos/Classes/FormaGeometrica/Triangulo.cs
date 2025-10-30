using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Orientacao.objetos.Classes.FormaGeometrica
{
    internal class Triangulo : Forma
    {
        private double[] Lados { get; set; } = new double[3];

        public Triangulo(double[] lados, double perimetro = 0) : base (perimetro)
        {
            Lados = lados;
            CalcularPerimetro();
        }

        public override void CalcularPerimetro()
        {
            double somaLados = 0;
            for (int i = 0; i < 3; i++)
            {
                somaLados += Lados[i];
            }
            Perimetro = somaLados;
        }
    }
}
