using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Orientacao.objetos.Classes
{
    public class Sistema
    {
        public static void AlterarValores(ref double n1, ref double n2, ref double n3)
        {
            n1 += 10;
            n2 /= 3;
            n3 *= 20;
        }
    }
}
