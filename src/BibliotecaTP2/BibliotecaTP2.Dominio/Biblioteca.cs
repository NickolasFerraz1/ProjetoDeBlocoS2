using BibliotecaTP2.Dominio.Enumeracoes;
using BibliotecaTP2.Dominio.Excecoes;
using System;
using System.Collections.Generic;
using System.Text;

namespace BibliotecaTP2.Dominio;

public  class Biblioteca
{
    private readonly List<Livro> livros = new List<Livro>();
    private readonly List<Membro> membros = new List<Membro>();
    private readonly List<Emprestimo> emprestimos = new List<Emprestimo>();
    private readonly List<Reserva> reservas = new List<Reserva>();
    private readonly List<Multa> multas = new List<Multa>();
    private int proximoCodigoEmprestimo = 1;
    private int proximoCodigoReserva = 1;
    private int proximoCodigoMulta = 1;

    public Biblioteca() { }

    public List<Emprestimo> ListarEmprestimos()
    {
        return new List<Emprestimo>(emprestimos);
    }
    public List<Multa> ListarMultas()
    {
        return new List<Multa>(multas);
    }
    public List<Reserva> ListarReservas()
    {
        return new List<Reserva>(reservas);
    }

    private bool MatriculaJaExiste(string matricula)
    {
        foreach(Membro membro in membros)
        {
            if (membro.Matricula == matricula)
            {
                return true;
            }
        }

        return false;
    }

    public Membro BuscarMembro(string matricula) 
    {
        foreach (Membro membro in membros)
        {
            if (membro.Matricula == matricula)
            {
                return membro;
            }
        }
        throw new MembroInvalidoException("Não existe nenhum membro com essa matrícula");
    }

    public void CadastrarMembro(Membro membro)
    {
        if (!membro.EhCadastroValido())
        {
            throw new MembroInvalidoException("Esse membro não possui um cadastro válido. Por favor revise as informações passadas");
        }
        if (MatriculaJaExiste(membro.Matricula))
        {
            throw new RegistroDuplicadoException("Já existe um membro com esse número de matrícula");
        }
        membros.Add(membro);

    }

    public void RemoverMembro(Membro membro)
    {
        foreach(Emprestimo emprestimo in emprestimos)
        {
            if (emprestimo.Membro == membro && emprestimo.EstaAtivo)
            {
                throw new RemocaoNaoPermitidaException("O membro possui um empréstimo ativo, não pode ser removido");
            }
        }

        foreach(Reserva reserva in reservas)
        {
            if(reserva.Membro == membro && reserva.Situacao == SituacaoReserva.Ativa)
            {
                throw new RemocaoNaoPermitidaException("O membro possui uma reserva ativa, não pode ser removido");
            }
        }

        foreach(Multa multa in multas)
        {
            if(multa.Membro == membro && multa.Situacao == SituacaoMulta.Pendente)
            {
                throw new RemocaoNaoPermitidaException("O membro possui uma multa pendente, não pode ser removido");
            }
        }
        membros.Remove(membro);
    }

    public void AtualizarMembro(Membro membro, string nome)
    {
        if (string.IsNullOrWhiteSpace(nome))
        {
            throw new EntradaInvalidaException("O nome do membro não pode ser vazio.");

        }
        membro.AlterarNome(nome);
    }
}
