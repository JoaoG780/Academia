using Academia.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace Academia.Interfaces
{
    public interface IPagamentoRepository
    {

        void Inserir(
            int matriculaId,
            Pagamento pagamento
        );
    }
}
