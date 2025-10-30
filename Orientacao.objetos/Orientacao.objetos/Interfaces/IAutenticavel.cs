using Orientacao.objetos.Classes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Orientacao.objetos.Interfaces
{
    internal interface IAutenticavel
    {
        public UsuarioSistema Autenticar(string user, string password);
        public void Deslogar();
    }
}
