using Academia.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace Academia.Interfaces
{
    public interface IAlunoRepository
    {

        void Inserir(Aluno aluno);

        List<Aluno> Listar();

        Aluno BuscarPorId(int id);

        void Atualizar(Aluno aluno);

        void Excluir(int id);
    }
}
