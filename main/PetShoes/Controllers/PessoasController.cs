using Microsoft.AspNetCore.Mvc;
using PetShoes.Database.Entidades;
using PetShoes.Model.Animais;
using PetShoes.Model.Pessoas;

namespace PetShoes.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class PessoasController : Controller
    {
        [HttpGet("")]
        public IEnumerable<PessoaResponseModel> GetPessoas()
        {
            return Pessoa.GetAll().Select(pessoa => new PessoaResponseModel(pessoa));
        }

        [HttpGet("{id}")]
        public PessoaResponseModel GetPessoa(int id)
        {
            return new PessoaResponseModel(Pessoa.Get(id));
        }

        [HttpPost("")]
        public int Postpessoa(PessoaRequestModel pessoaRequest)
        {
            var pessoa = pessoaRequest.GetEntidade();
            pessoa.Save();

            return pessoa.Id.Value;
        }

        [HttpPut("{id}")]
        public PessoaResponseModel PutPessoa(int id, PessoaRequestModel pessoaRequest)
        {
            var pessoa = Pessoa.Get(id);
            if (pessoa == null)
            {
                throw new Exception("Animal inexistente!");
            }
            else
            {
                pessoa.Nome = pessoaRequest.Nome;
                pessoa.Cpf = pessoaRequest.Cpf;
                pessoa.DataNascimento = pessoaRequest.DataNascimento;
                pessoa.Email = pessoaRequest.Email;
                pessoa.Telefone = pessoaRequest.Telefone;
                pessoa.Endereco = pessoaRequest.Endereco;
                pessoa.TipoUsuario = pessoaRequest.TipoUsuario;

                pessoa.Save();
                return new PessoaResponseModel(pessoa);
            }
        }

        [HttpDelete("{id}")]
        public bool DeletePessoa(int id)
        {
            var pessoa = Pessoa.Get(id);

            if (pessoa == null)
            {
                // return false;
                throw new Exception("Pessoa inexistente!");
            }
            else
            {
                pessoa.Delete();
                return true;
            }
        }
    }
}
