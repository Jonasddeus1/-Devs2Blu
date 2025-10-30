using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Channels;
using System.Threading.Tasks;
using static System.Net.Mime.MediaTypeNames;

namespace Orientacao.objetos.Classes
{
    public class Produto
    {
        public string Nome { get; private set; }
        public double Preco { get; private set; }
        public int QuantidadeEstoque { get; private set; }


        public Produto(string nome, double preco)
        {
            Nome = nome;
            Preco = preco;
        }

        public Produto(string nome, double preco, int quantidadeEstoque)
        {
            Nome = nome;
            Preco = preco;
            QuantidadeEstoque = quantidadeEstoque;
        }

        public static List<Produto> Comprar(List<Produto> produtos, double valorPagamento, out double troco)
        {
            double valorTotalCompra = 0;
            foreach (var produto in produtos)
            {
                valorTotalCompra += produto.Preco;
            }

            if (valorTotalCompra > valorPagamento)
            {
                troco = valorTotalCompra - valorPagamento;
                return null;
            }
            else
            {
                troco = valorPagamento - valorTotalCompra;
                return produtos;
            }
        }

        public StringBuilder ExibirInfo()
        {
            var sb = new StringBuilder();

            CultureInfo brazilianCulture = new CultureInfo("pt-BR");

            sb.AppendLine("Relatório do produto");
            sb.AppendLine($"Nome: {Nome}");
            sb.AppendLine($"Preco: {Preco.ToString("c", brazilianCulture)}");
            sb.AppendLine($"Quantidade: {QuantidadeEstoque}");

            return sb;
        }

        public void AtualizarEstoque(int quantidade)
        {
            QuantidadeEstoque =+ quantidade;
        }

        public static string CadastrarProduto(double preco, bool internacional)
        {
            CultureInfo brazilianCulture = new CultureInfo("pt-BR");
            CultureInfo americanCulture = new CultureInfo("en-US");

            if (internacional)
            {
                return $"{preco.ToString("C", americanCulture)}";
            }
            else
            {
                return $"{preco.ToString("C", brazilianCulture)}";
            }
        }
    }
}
