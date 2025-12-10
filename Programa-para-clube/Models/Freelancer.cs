using System;
using System.Collections.Generic;
using System.Text;

namespace Programa_para_clube.Models
{
    public class Freelancer : Funcionario
    {
        public Freelancer(string nome, string cargo, double valorProjeto) : base (nome, cargo)
        {
            ValorProjeto = valorProjeto;
        }

        public double ValorProjeto { get; set; }
    }
}
