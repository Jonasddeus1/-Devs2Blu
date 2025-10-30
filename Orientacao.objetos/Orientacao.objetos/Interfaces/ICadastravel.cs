using Orientacao.objetos.Classes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Orientacao.objetos.Interfaces
{
    internal interface ICadastravel
    {
        public int Id { get; set; }

        public UsuarioSistema AutenticarCadastro();
        public void CadastrarUsuario(UsuarioSistema usuario);
    }
}
