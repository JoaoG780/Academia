using System;
using System.Collections.Generic;
using System.Text;

namespace Academia.Models
{
    public class Pagamento
    {

        public int Id { get; set; }

        public StatusPagamento Status { get; set; }

        public decimal Valor { get; set; }

        public DateTime DataPagamento { get; set; }
    }
}
