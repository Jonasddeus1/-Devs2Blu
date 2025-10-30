using Microsoft.AspNetCore.Mvc;
using PetShoes.Database.Entidades;
using PetShoes.Model.Animais;

namespace PetShoes.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class AnimaisController : Controller
    {
        [HttpGet("")]
        public IEnumerable<AnimalResponseModel> GetAnimais()
        {
            return Animal.GetAll().Select(animal => new AnimalResponseModel(animal));
        }

        [HttpGet("{id}")]
        public AnimalResponseModel GetAnimal(int id)
        {
            return new AnimalResponseModel(Animal.Get(id));
        }

        [HttpPost("")]
        public int PostAnimais(AnimalRequestModel animalRequest)
        {
            var animal = animalRequest.GetEntidade();
            animal.Save();

            return animal.Id.Value;
        }

        [HttpPut("{id}")]
        public AnimalResponseModel PutAnimal(int id, AnimalRequestModel animalRequest)
        {
            var animal = Animal.Get(id);
            if (animal == null)
            {
                throw new Exception("Animal inexistente!");
            }
            else
            {
                animal.Nome = animalRequest.Nome;
                animal.Idade = animalRequest.Idade;
                animal.Porte = animalRequest.Porte;
                animal.Raca = animalRequest.Raca;
                animal.Sexo = animalRequest.Sexo;
                animal.Castrado = animalRequest.Castrado;
                animal.Vacinado = animalRequest.Vacinado;
                animal.Temperamento = animalRequest.Temperamento;
                animal.ObservacoesMedicas = animalRequest.ObservacoesMedicas;
                animal.Status = animalRequest.Status;

                animal.Save();
                return new AnimalResponseModel(animal);
            }

        }

        [HttpDelete("{id}")]
        public bool DeleteAnimal(int id)
        {
            var animal = Animal.Get(id);

            if (animal == null)
            {
                // return false;
                throw new Exception("Animal inexistente!");
            }
            else
            {
                animal.Delete();
                return true;
            }
        }



        //[HttpPost("")]
        //public Guid PostAnimais(AnimalRequestModel animalRequest)
        //{
        //    var auxGuid = Guid.NewGuid();
        //    Animais.Add(new AnimalResponseModel()
        //    {
        //        Id = auxGuid,
        //        Nome = animalRequest.Nome,
        //        Cor = animalRequest.Cor,
        //        IdadeEmMeses = animalRequest.IdadeEmMeses
        //    });

        //    return auxGuid;
        //}

        //[HttpPut("{id}")]
        //public AnimalResponseModel PutAnimal(Guid id, AnimalRequestModel animalRequest)
        //{
        //    // Substituivel por foreach
        //    var animal = Animais.First(animalBusca => animalBusca.Id == id);

        //    animal.Nome = animalRequest.Nome;
        //    animal.Cor = animalRequest.Cor;
        //    animal.IdadeEmMeses = animalRequest.IdadeEmMeses;

        //    return animal;
        //}

        //[HttpDelete("{id}")]
        //public bool DeleteAnimal(Guid id)
        //{
        //    var animal = Animais.First(animalBusca => animalBusca.Id == id);
        //    Animais.Remove(animal);

        //    return true;
        //}
    }
}