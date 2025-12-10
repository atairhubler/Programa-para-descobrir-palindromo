using System;
using System.Collections.Generic;
using System.Text;

namespace Programa_para_clube.Models
{
    public class Interno : Funcionario
    {
        public Interno(string nome, string cargo, double salario) : base(nome, cargo)
        {
            Salario = salario;
        }

        public double Salario { get; set; }
    }
}
