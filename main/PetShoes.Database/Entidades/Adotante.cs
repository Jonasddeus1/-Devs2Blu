using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PetShoes.Database.Entidades
{
    //public class Adotante
    //{
    //    public int? Id { get; set; }
    //    public string Nome { get; set; }
    //    public int Idade { get; set; }
    //    public string Cpf { get; set; }



    //    public static List<Adotante> GetAll()
    //    {
    //        var result = new List<Adotante>();

    //        try
    //        {
    //            using (var conn = new MySqlConnection(Connection.CONNECTION_STRING))
    //            {
    //                conn.Open();
    //                string query = @"SELECT ID_ANIMAL, 
    //                                NOME, IDADE_ESTIMADA, PORTE,
    //                                RACA, SEXO, CASTRADO, VACINADO, TEMPERAMENTO, 
    //                                OBSERVACOES_MEDICAS, STATUS_ADOCAO, DATA_CADASTRO 
    //                                FROM ANIMAIS";

    //                var cmd = new MySqlCommand(query, conn);
    //                using (var reader = cmd.ExecuteReader())
    //                {
    //                    while (reader.Read())
    //                    {
    //                        var animal = new Animal();

    //                        //animal.Id = reader.GetInt32("ID_ANIMAL");
    //                        animal.Id = reader.GetInt32(0);
    //                        animal.Nome = reader.GetString(1);
    //                        animal.Idade = reader.GetInt32(2);
    //                        animal.Porte = reader.GetString(3);
    //                        animal.Raca = reader.GetString(4);
    //                        animal.Sexo = reader.GetString(5);
    //                        animal.Castrado = reader.GetInt32(6) > 0;
    //                        animal.Vacinado = reader.GetInt32(7) > 0;
    //                        animal.Temperamento = reader.GetString(8);
    //                        animal.ObservacoesMedicas = reader.GetString(9);
    //                        animal.Status = reader.GetString(10);
    //                        animal.DataCadastro = reader.GetDateTime(11);

    //                        result.Add(animal);
    //                    }
    //                }
    //            }
    //        }
    //        catch (Exception error)
    //        {
    //            throw new Exception($"Erro ao buscar animais na base de dados. Mensagem: {error.Message}");
    //        }

    //        return result;
    //    }
    //}
}
