using System;
using System.Collections.Generic;
using System.Text;

namespace Programa_para_clube.Models
{
    public class Funcionario
    {
        public Funcionario(string nome, string cargo)
        {
            Nome = nome;
            Cargo = cargo;
        }

        public string Nome { get; set; }
        public string Cargo { get; set; }
    }
}
