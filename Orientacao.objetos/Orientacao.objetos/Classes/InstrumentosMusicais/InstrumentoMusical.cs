using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Orientacao.objetos.Classes.InstrumentosMusicais
{
    internal class InstrumentoMusical
    {
        private const string SOM_PADRAO = "Indefinido";
        public string Nome { get; private set; }
        public string Som { get; private set; }

        public InstrumentoMusical(string nome, string som = SOM_PADRAO)
        {
            Nome = nome;
            Som = som;
        }
    
        public void ExibirInformacaoInstrumento()
        {
            Console.WriteLine($"Nome: {Nome}");
            Tocar();
        }

        public virtual void Tocar()
        {
            Console.WriteLine($"Som: {Som}");
        }
    }
}
