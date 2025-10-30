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
    }
}
