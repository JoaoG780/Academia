using System;
using System.Collections.Generic;
using System.Text;

namespace Academia.Models
{

    public class Aluno
    {

        public int Id { get; set; }

        public string Nome { get; set; }

        public Matricula Matricula { get; set; }
    }
}
