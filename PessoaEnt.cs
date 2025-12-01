using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AjudaAI
{
    public class PessoaEnt
    {
        private int nome;
        private string senha;
        private string email;

        public int Nome { get => nome; set => nome = value; }
        public string Senha { get => senha; set => senha = value; }
        public string Email { get => email; set => email = value; }
    }
}
