using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Orientacao.objetos.Utils
{
    internal class ConsoleUtils
    {
        public static void MensagemErro()
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine("Usuário ou senha inválido(s)");
            Console.ForegroundColor = ConsoleColor.Gray;
            Console.ReadKey();
            Console.Clear();
        }

        public static void MensagemCadastroEfetuado()
        {
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine("Cadastro Efetuado :)");
            Console.ForegroundColor = ConsoleColor.Gray;
            Console.ReadKey();
            Console.Clear();
        }
    }
}
