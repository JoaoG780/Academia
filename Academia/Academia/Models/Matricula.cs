using System;
using System.Collections.Generic;
using System.Text;

namespace Academia.Models
{

    public class Matricula
    {

        public int Id { get; set; }

        public StatusMatricula Status { get; set; }

        public DateTime DataFim { get; set; }

        public List<Pagamento> Pagamentos { get; set; }
    }
}
