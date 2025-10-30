using Orientacao.objetos.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Orientacao.objetos.Classes
{
    internal class UsuarioSistema : IAutenticavel, ICadastravel
    {
        static List<UsuarioSistema> usuariosBanco = new List<UsuarioSistema>()
        {
                new UsuarioSistema("Robson", 30, "rob123", "rob321"),
                new UsuarioSistema("Ronaldo", 32, "roni123", "roni321"),
                new UsuarioSistema("Alex", 25, "alex123", "alex321")
        };
        private static int _ContadorId;
        public int Id { get; set; }
        private string Nome { get; set; }
        private string User { get; set; }
        private string Password { get; set; }
        private int Idade { get; set; }
        

        public UsuarioSistema()
        {
        }

        private UsuarioSistema(string nome, int idade, string user, string password)
        {
            Nome = nome;
            Idade = idade;
            User = user;
            Password = password;
            _ContadorId++;
            Id = _ContadorId;
        }

        public UsuarioSistema(string user, string password)
        {
            User = user;
            Password = password;
        }

        public void ExibirInformações()
        {
            foreach (var usuario in usuariosBanco)
            {
                if (usuario.Id == Id)
                {
                    Console.WriteLine($"Nome: {usuario.Nome}");
                    Console.WriteLine($"Idade: {usuario.Idade}");
                }
            }
        }

        public static void ListarUsuarios()
        {
            foreach (var usuario in usuariosBanco)
            {
                Console.WriteLine($"(ID: {usuario.Id} / NOME: {usuario.Nome} / IDADE: {usuario.Idade} / USUARIO: {usuario.User} / SENHA: {usuario.Password})");
            }
        }

        public UsuarioSistema Autenticar(string user, string password)
        {
            foreach (var usuarioBanco in usuariosBanco)
            {
                if (usuarioBanco.User == user && usuarioBanco.Password == password)
                {
                    return usuarioBanco;
                }
            }
            return null;
        }

        public void Deslogar()
        {
            Console.Clear();
            Console.ForegroundColor = ConsoleColor.Red;
            Console.Write("DESLOGANDO");
            Thread.Sleep(400);
            Console.Write("*");
            Thread.Sleep(400);
            Console.Write("*");
            Thread.Sleep(400);
            Console.Write("*");
            Console.ForegroundColor = ConsoleColor.Gray;
            Console.Clear();
        }

        public UsuarioSistema AutenticarCadastro()
        {
            Console.WriteLine("===Cadastrar Usuario===\n");

            Console.Write("Usuario: ");
            string entradaUsuario = Console.ReadLine();
            Console.Write("Idade: ");
            int.TryParse(Console.ReadLine(), out int idade);
            Console.Write("Usuario: ");
            string usuario = Console.ReadLine();
            Console.Write("Senha: ");
            string senha = Console.ReadLine();

            UsuarioSistema usuarioSistema = new UsuarioSistema(entradaUsuario, idade, usuario, senha);
            return usuarioSistema;
        }

        public void CadastrarUsuario(UsuarioSistema usuario)
        {
            usuariosBanco.Add(usuario);
        }
    }
}
