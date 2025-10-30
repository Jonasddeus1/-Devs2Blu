using PetShoes.Database;
using PetShoes.Database.Entidades;

namespace PetShoes.Model.Pessoas
{
    public class PessoaResponseModel
    {
        public int? Id { get; set; }
        public string Nome { get; set; }
        public string Cpf { get; set; }
        public DateTime DataNascimento { get; set; }
        public string Email { get; set; }
        public string Telefone { get; set; }
        public string Endereco { get; set; }
        public string TipoUsuario { get; set; }

        public PessoaResponseModel() { }

        public PessoaResponseModel(Pessoa pessoa)
        {
            Id = pessoa.Id;
            Nome = pessoa.Nome;
            Cpf = pessoa.Cpf;
            DataNascimento = pessoa.DataNascimento;
            Email = pessoa.Email;
            Telefone = pessoa.Telefone;
            Endereco = pessoa.Endereco;
            TipoUsuario = pessoa.TipoUsuario;
        }
    }
}
