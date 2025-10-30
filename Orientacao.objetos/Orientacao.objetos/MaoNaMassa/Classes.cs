using Orientacao.objetos.Classes;
using Orientacao.objetos.Classes.Animais;
using Orientacao.objetos.Classes.FormaGeometrica;
using Orientacao.objetos.Classes.InstrumentosMusicais;
using Orientacao.objetos.Utils;
using System;
using System.Collections.Generic;
using System.ComponentModel.Design;
using System.Data;
using System.Globalization;
using System.Linq;
using System.Net.Http.Headers;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;

namespace Orientacao.objetos.MaoNaMassa
{
    public class Classes
    {
        // ALUNO
        //public static void Executar()
        //{
        //    Aluno aluno = new Aluno("Jonas", "95655468435", 22);

        //    StringBuilder sb = aluno.ExibirInfo();
        //    Console.WriteLine(sb);
        //}

        //CONTA BANCARIA
        //public static void Executar()
        //{
        //    CultureInfo brazilianCulture = new CultureInfo("pt-BR");
        //    string opcao = "";
        //    bool desejaSair = false;
        //    const int CINQUENTA_POR_CENTO = 2;
        //    const decimal PERCENTUAL = 0.2M;

        //    new ContaBancaria("Marco", 5000, NivelConta.Pobre);
        //    new ContaBancaria("Joel", 189573254, NivelConta.Rico);
        //    new ContaBancaria("Diego", 850350, NivelConta.Medio);

        //    do
        //    {
        //        do
        //        {
        //            Console.Clear();
        //            Console.WriteLine("___MAZE_BANK___\n");
        //            Console.WriteLine($"Total de contas cadastradas: {ContaBancaria.Contador}");
        //            Console.WriteLine($"Saldo total de todas as contas: R${ContaBancaria.SaldoTotal.ToString("N", brazilianCulture)}\n");
        //            Console.WriteLine("1 - Cadastrar conta");
        //            Console.WriteLine("2 - Empréstimo");
        //            Console.WriteLine("3 - Sair");

        //            Console.Write("\nOpção: ");
        //            opcao = Console.ReadLine();

        //            if (opcao != "1" && opcao != "2" && opcao != "3")
        //            {
        //                Console.WriteLine("\nOpção inválida!!!");
        //                Console.ReadKey();
        //            }

        //        } while (opcao != "1" && opcao != "2" && opcao != "3");

        //        if (opcao == "1")
        //        {
        //            string entradaNome = "";
        //            decimal saldoInicial;
        //            do
        //            {
        //                Console.Clear();
        //                Console.WriteLine("Cadastro de conta\n");
        //                Console.Write("Nome: ");
        //                entradaNome = Console.ReadLine();
        //                Console.Write("Saldo Inicial: ");
        //                decimal.TryParse(Console.ReadLine(), out saldoInicial);

        //                if (entradaNome == "" || saldoInicial <= 0)
        //                {
        //                    Console.WriteLine("\nNome ou saldo inválido!!!");
        //                    Console.ReadKey();
        //                }
        //                else
        //                {
        //                    var conta = new ContaBancaria(entradaNome, saldoInicial, saldoInicial < 20000 ? NivelConta.Pobre : saldoInicial < 100000 ? NivelConta.Medio : NivelConta.Rico);
        //                    Console.WriteLine("\nCadastro efetuado :)");
        //                    Console.ReadKey();
        //                }
        //            } while (entradaNome == "" || saldoInicial <= 0);
        //        }
        //        else if (opcao == "2")
        //        {
        //            var conta = new ContaBancaria("Jonas de Deus", 10000, NivelConta.Pobre);

        //            Console.Clear();
        //            Console.WriteLine("Empréstimo\n");

        //            Console.Write("Informe sua renda: ");
        //            decimal.TryParse(Console.ReadLine(), out decimal renda);
        //            Console.Write("Informe o valor para empréstimo: ");
        //            decimal.TryParse(Console.ReadLine(), out decimal valor);

        //            conta.DeclararRenda(renda);

        //            if (valor > (conta.Renda / CINQUENTA_POR_CENTO))
        //            {
        //                Console.WriteLine("\nEmpréstimo não pode ser efetuado. Renda baixa!!!");
        //                Console.ReadKey();
        //            }
        //            else
        //            {
        //                if ((ContaBancaria.SaldoTotal * PERCENTUAL) < valor)
        //                {
        //                    Console.WriteLine("\nEmpréstimo não pode ser efetuado. Banco não tem caixa!!!");
        //                    Console.ReadKey();
        //                }
        //                else
        //                {
        //                    conta.EfetuarEmprestimo(valor);
        //                    Console.WriteLine("\nEmpréstimo realizado com sucesso!");
        //                    Console.WriteLine($"Saldo atualizado: {conta.Saldo}");
        //                    Console.ReadKey();
        //                }
        //            }

        //            //if (valor <= (conta.Renda / CINQUENTA_POR_CENTO) && (ContaBancaria.SaldoTotal * PERCENTUAL) >= valor)
        //            //{
        //            //    conta.Depositar(valor);
        //            //    Console.WriteLine("\nEmpréstimo realizado com sucesso!");
        //            //    Console.WriteLine($"Saldo atualizado: {conta.Saldo}");
        //            //    Console.ReadKey();
        //            //}
        //            //else
        //            //{
        //            //    Console.WriteLine("\nRenda ou caixa insuficiente :(");
        //            //    Console.ReadKey();
        //            //}
        //        }
        //        else
        //        {
        //            desejaSair = true;
        //        }
        //    } while (!desejaSair);
        //}

        // PRODUTO
        //public static void Executar()
        //{
        //    List<Produto> produtos = new List<Produto>();
        //    double valorTotalCompra = 0;

        //    produtos.Add(new Produto("Requeijão 400g", 14.50));
        //    produtos.Add(new Produto("Doritos 300g", 21.99));
        //    produtos.Add(new Produto("Queijo Mussarela 400g", 18.69));
        //    produtos.Add(new Produto("Coca-cola 2L", 8.90));
        //    produtos.Add(new Produto("Budweiser 450ml", 4.79));
        //    produtos.Add(new Produto("Carne Moída 1kg", 30.79));

        //    Console.WriteLine("===NOTA_FISCAL===\n");
        //    foreach (Produto produto in produtos)
        //    {
        //        valorTotalCompra += produto.Preco;
        //        Console.WriteLine($"{produto.Nome} : {produto.Preco}");
        //    }
        //    Console.WriteLine($"\nTOTAL = {valorTotalCompra}");

        //    Console.Write("Dinheiro: ");
        //    double.TryParse(Console.ReadLine(), out double valorEntrada);
        //    Console.Clear();


        //    List<Produto> produtosRetornados = new List<Produto>();
        //    produtosRetornados = Produto.Comprar(produtos, valorEntrada, out double troco);

        //    if (produtosRetornados == null)
        //    {
        //        Console.WriteLine("Dinheiro insuficiente, deixe os produtos :(");
        //        Console.WriteLine($"Faltaram {troco.ToString("C2")}");
        //    }
        //    else
        //    {
        //        foreach (var produtoRetornado in produtosRetornados)
        //        {
        //            valorTotalCompra += produtoRetornado.Preco;
        //        }
        //        Console.WriteLine("Compra realizada, Pegue seus produtos :)\n");
        //        Console.WriteLine($"{valorTotalCompra.ToString("C2")} - Valor total da compra");
        //        Console.WriteLine($"{valorEntrada.ToString("C2")} - valor pago");
        //        Console.WriteLine($"{troco.ToString("C2")} - Troco");
        //    }
        //}

        // SISTEMA
        //public static void Executar()
        //{
        //    double[] numeros = new double[3];

        //    for (int i = 0; i < 3; i++)
        //    {
        //        Console.Write($"Informe o {i+1}º número: ");
        //        numeros[i] = double.Parse(Console.ReadLine());
        //    }

        //    Console.WriteLine();
        //    Sistema.AlterarValores(ref numeros[0], ref numeros[1], ref numeros[2]);

        //    for (int i = 0; i < 3; i++)
        //    {
        //        Console.WriteLine($"{i+1}º número: {numeros[i]}");
        //    }
        //}

        // ANIMAL
        //public static void Executar()
        //{
        //    List<Animal> animais = new List<Animal>()
        //    {
        //        new Animal("Indefinido", "Indefinido"),
        //        new Cachorro("Dogson", "Caninos"),
        //        new Gato("Catson", "gatitos"),
        //    };

        //    foreach (var animal in animais)
        //    {
        //        animal.ExibirInformacoesAnimal();
        //        Thread.Sleep(500);
        //        Console.WriteLine("");
        //    }
        //}

        // INSTRUMENTO MUSICAL
        //public static void Executar()
        //{
        //    InstrumentoMusical[] instrumentosMusicais = new InstrumentoMusical[10];

        //    instrumentosMusicais[0] = new InstrumentoDeCorda("Berimbau", 1);
        //    instrumentosMusicais[1] = new InstrumentoDeCorda("Arpa", 46);
        //    instrumentosMusicais[2] = new Violao("Violão Preto", 6);
        //    instrumentosMusicais[3] = new Violao("Violão Elétrico Marrom", 6);
        //    instrumentosMusicais[4] = new Violao("Viola", 12);
        //    instrumentosMusicais[5] = new Piano("Piano Acústico Preto", 245);
        //    instrumentosMusicais[6] = new Piano("Piano Acústico Marrom", 250);
        //    instrumentosMusicais[7] = new Piano("Piano Eletrônico Preto", 240);
        //    instrumentosMusicais[8] = new Tambor("Tambor do Flamengo");
        //    instrumentosMusicais[9] = new Tambor("Tambor Azul");


        //    foreach (var instrumentoMusical in instrumentosMusicais)
        //    {
        //        instrumentoMusical.ExibirInformacaoInstrumento();
        //        Thread.Sleep(500);
        //        Console.WriteLine("");
        //        instrumentoMusical.ToString();
        //    }
        //}



        //public static void Executar()
        //{
        //    Forma[] formas = new Forma[6];

        //    formas[0] = new Triangulo(new double[] { 5, 7, 8 });
        //    formas[1] = new Triangulo(new double[] { 3, 2, 3 });
        //    formas[2] = new Triangulo(new double[] { 4, 6, 6 });
        //    formas[3] = new Retangulo(20, 15);
        //    formas[4] = new Retangulo(10, 7);
        //    formas[5] = new Retangulo(12, 10);



        //    Console.WriteLine("===FORMAS_GEOMÉTRICAS===\n");

        //    for (int i = 0; i < formas.Length; i++)
        //    {
        //        if (formas[i] is Triangulo)
        //        {
        //            Console.WriteLine($"Triangulo com o perímetro: {formas[i].Perimetro}");
        //        }
        //        else
        //        {
        //            Console.WriteLine($"Retangulo com o perímetro: {formas[i].Perimetro}");
        //        }
        //    }
        //}


        //public static void Executar()
        //{
        //    UsuarioSistema usuarioSistema;
        //    bool autenticado = false;
        //    bool deslogar = false;


        //        do
        //        {
        //            usuarioSistema = new UsuarioSistema();
        //            Console.WriteLine("==LOGIN==\n");

        //            Console.Write("User: ");
        //            string entradaUser = Console.ReadLine();
        //            Console.Write("Password: ");
        //            string entradaSenha = Console.ReadLine();

        //            usuarioSistema = usuarioSistema.Autenticar(entradaUser, entradaSenha);

        //            if (usuarioSistema == null)
        //            {
        //                ConsoleUtils.MensagemErro();
        //            }
        //            else
        //            {
        //                autenticado = true;
        //                Console.Clear();
        //            }
        //        } while (!autenticado);

        //        char opcao = '0';
        //        do
        //        {
        //            Console.WriteLine("===SISTEMA===\n");

        //            Console.WriteLine("Informações do usuário");
        //            usuarioSistema.ExibirInformações();
        //            Console.WriteLine("");

        //            Console.WriteLine("1 - Cadastrar usuário");
        //            Console.WriteLine("2 - Usuário cadastrados");
        //            Console.WriteLine("3 - Deslogar");

        //            Console.Write("\nOpção: ");


        //            if (!char.TryParse(Console.ReadLine(), out opcao) && (opcao != '1' && opcao != '2'))
        //            {
        //                ConsoleUtils.MensagemErro();
        //            }
        //            else
        //            {
        //                Console.Clear();
        //                switch (opcao)
        //                {
        //                    case '1':
        //                        usuarioSistema = usuarioSistema.AutenticarCadastro();
        //                        usuarioSistema.CadastrarUsuario(usuarioSistema);

        //                        if (usuarioSistema != null)
        //                        {
        //                            ConsoleUtils.MensagemCadastroEfetuado();
        //                        }
        //                        Console.Clear();
        //                        break;
        //                    case '2':
        //                        Console.WriteLine("===\nUsuario Cadastrado===\n");
        //                        UsuarioSistema.ListarUsuarios();
        //                        Console.WriteLine("");

        //                        Console.WriteLine("Pressione qualquer tecla para voltar");
        //                        Console.ReadKey();
        //                        Console.Clear();
        //                        break;
        //                    case '3':
        //                        deslogar = true;
        //                        break;
        //                }
        //            }
        //        } while (!deslogar);

        //    usuarioSistema.Deslogar();
        //}

        public static void Executar()
        {
            Console.WriteLine("===CARROS_CADASTRADOS===\n");

            List<Carro> carros = new List<Carro>()
            {
                new Carro("Volkswagen", "Gol", "Prata", 2001),
                new Carro("Toyota", "Supra", "Branco", 1989),
                new Carro("Nissan", "Skyline", "Branco", 1985),
                new Carro("Chevrolet", "Corsa", "Preto", 1998),
                new Carro("Volkswagen", "Jetta", "Branco", 2020)
            };

            foreach (Carro carro in carros)
            {
                Console.WriteLine($"{carro.ID} - {carro.Marca} - {carro.Modelo} - {carro.Cor} - {carro.Ano}");
            }

            Console.WriteLine("\nCARROS_BRANCOS");
            var selecionadosCor = carros.Where(carro => carro.Cor == "Branco");
            foreach (Carro item in selecionadosCor)
            {
                Console.WriteLine($"{item.ID} - {item.Marca} - {item.Modelo} - {item.Ano}");
            }


            Console.WriteLine("\nCARROS_ORDENADOS_POR_ANO");
            var selecionadosAno = carros.OrderBy(carro => carro.Ano);
            foreach (var item in selecionadosAno)
            {
                Console.WriteLine($"{item.ID} - {item.Marca} - {item.Modelo} - {item.Ano}");
            }



            Console.Write("\nSeleciona um carros cadastrado: ");
            int idCarro = int.Parse(Console.ReadLine());

            var carroSelecionadoId = carros.First(i => i.ID == idCarro);
            Console.WriteLine($"{carroSelecionadoId.ID} - {carroSelecionadoId.Marca} - {carroSelecionadoId.Modelo} - {carroSelecionadoId.Ano}");
        }
    };
};
            
