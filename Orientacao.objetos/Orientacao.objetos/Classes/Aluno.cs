using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Orientacao.objetos.Classes
{
    public class Aluno
    {
        private const int QUANTIDADE_MESES_ANO = 12;
        public string Nome { get; private set; }
        public string Matricula { get; private set; }
        public int Idade { get; private set; }

        public int CalcularIdadeEmMeses(int idade)
        {
            return idade * QUANTIDADE_MESES_ANO;
        }

        public StringBuilder ExibirInfo()
        {
            var sb = new StringBuilder();

            sb.AppendLine("Apresentação Aluno");
            sb.AppendLine($"Nome: {Nome}");
            sb.AppendLine($"Idade: {Idade}");
            sb.AppendLine($"Matrícula: {Matricula}");

            return sb;
        }

        public Aluno(string nome, int idade)
        {
            Nome = nome;
            Idade = idade;
        }
        public Aluno(string nome, string matricula, int idade)
        {
            Nome = nome;
            Matricula = matricula;
            Idade = idade;
        }
    }
}
