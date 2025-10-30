using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Orientacao.objetos.Classes.FormaGeometrica
{
    internal class Retangulo : Forma
    {
        private const int FATOR_MULTIPLICACAO_RETANGULO = 2;
        private double Base { get; set; }
        private double Altura { get; set; }

        public Retangulo(double basee, double altura, double perimetro = 0) : base(perimetro)
        {
            Base = basee;
            Altura = altura;
            CalcularPerimetro();
        }

        public override void CalcularPerimetro()
        {
            Perimetro = ((Base * FATOR_MULTIPLICACAO_RETANGULO) + (Altura * FATOR_MULTIPLICACAO_RETANGULO));
        }
    }
}
