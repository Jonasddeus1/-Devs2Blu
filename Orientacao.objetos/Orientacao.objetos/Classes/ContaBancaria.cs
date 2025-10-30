using Orientacao.objetos.MaoNaMassa;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Orientacao.objetos.Classes
{
    public class ContaBancaria
    {
        private static int _Contador = 0;
        private static decimal _SaldoTotal = 0;
        public static int Contador { get => _Contador; }
        public static decimal SaldoTotal { get => _SaldoTotal; }
        public NivelConta Nivel { get; set; }



        private decimal _Renda = 0;
        public string Titular { get; private set; }
        public decimal Saldo { get; private set; }
        public decimal Renda { get => _Renda; }
        


        public ContaBancaria(string titular, NivelConta nivel)
        {
            Titular = titular;
            Nivel = nivel;
            _Contador++;
        }
        public ContaBancaria(string titular, decimal saldo, NivelConta nivel)
        {
            Titular = titular;
            Nivel = nivel;
            Depositar(saldo);
            _Contador++;
        }

        public decimal Depositar(decimal valor)
        {
            _SaldoTotal += valor;
            return Saldo += valor;
        }

        public decimal Sacar(decimal valor)
        {
            _SaldoTotal -= valor;
            return Saldo -= valor;
        }

        public decimal ExibirSaldo()
        {
            return Saldo;
        }

        public void DeclararRenda(decimal valor)
        {
            _Renda = valor;
        }

        public void EfetuarEmprestimo(decimal valor)
        {
            Depositar(valor);
        }
    }
}