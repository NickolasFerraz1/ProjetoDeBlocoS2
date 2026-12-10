using BibliotecaTP2.Dominio.Enumeracoes;
using BibliotecaTP2.Dominio.Excecoes;
using System;
using System.Collections.Generic;
using System.Text;

namespace BibliotecaTP2.Dominio;

public class Biblioteca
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
        foreach (Membro membro in membros)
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
        foreach (Emprestimo emprestimo in emprestimos)
        {
            if (emprestimo.Membro == membro && emprestimo.EstaAtivo)
            {
                throw new RemocaoNaoPermitidaException("O membro possui um empréstimo ativo, não pode ser removido");
            }
        }

        foreach (Reserva reserva in reservas)
        {
            if (reserva.Membro == membro && reserva.Situacao == SituacaoReserva.Ativa)
            {
                throw new RemocaoNaoPermitidaException("O membro possui uma reserva ativa, não pode ser removido");
            }
        }

        foreach (Multa multa in multas)
        {
            if (multa.Membro == membro && multa.Situacao == SituacaoMulta.Pendente)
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

    //==== ACERVO ====
    private bool IsbnJaExiste(string isbn)
    {
        foreach (Livro livro in livros)
        {
            if (livro.Isbn == isbn)
            {
                return true;
            }
        }
        return false;
    }

    private bool CodigoPatrimonioJaExiste(string codigoPatrimonio)
    {
        foreach (Livro livro in livros)
        {
            foreach (Exemplar exemplar in livro.Exemplares)
            {
                if (exemplar.CodigoPatrimonio == codigoPatrimonio)
                {
                    return true;
                }
            }
        }
        return false;
    }

    public Exemplar BuscarExemplar(string codigoPatrimonio)
    {
        foreach (Livro livro in livros)
        {
            foreach (Exemplar exemplar in livro.Exemplares)
            {
                if (exemplar.CodigoPatrimonio == codigoPatrimonio)
                {
                    return exemplar;
                }
            }
        }
        throw new ExemplarNaoEncontradoException("Exemplar não existe.");
    }

    public void CadastrarLivro(Livro livro)
    {
        if (string.IsNullOrWhiteSpace(livro.Titulo) || string.IsNullOrWhiteSpace(livro.Autor) || string.IsNullOrWhiteSpace(livro.Isbn))
        {
            throw new EntradaInvalidaException("Não é possível cadastrar o livro, pois uma ou mais informações estão inválidas");
        }

        if (IsbnJaExiste(livro.Isbn))
        {
            throw new RegistroDuplicadoException("Já existe um livro com esse Isbn");
        }

        livros.Add(livro);
    }

    public void AtualizarLivro(Livro livro, string titulo, string autor, string isbn)
    {
        if (string.IsNullOrWhiteSpace(titulo) || string.IsNullOrWhiteSpace(autor) || string.IsNullOrWhiteSpace(isbn))
        {
            throw new EntradaInvalidaException("Não é possível atualizar o livro, pois uma ou mais informações estão inválidas");
        }

        if (isbn != livro.Isbn && IsbnJaExiste(isbn))
        {
            throw new RegistroDuplicadoException("Já existe um livro com esse Isbn");
        }

        livro.AtualizarDados(titulo, autor, isbn);
    }

    public void RemoverLivro(Livro livro)
    {
        if (livro.PossuiExemplares())
        {
            throw new RemocaoNaoPermitidaException("Não pode remover o livro, pois ele possui exemplares");
        }
        livros.Remove(livro);
    }

    public Exemplar CadastrarExemplar(Livro livro, string codigoPatrimonio)
    {
        foreach(Livro livroUmPorUm in livros)
        {
            if (!livros.Contains(livro))
            {
                throw new LivroNaoEncontradoException("Livro não encontrado");
            }
        }

        if (string.IsNullOrWhiteSpace(codigoPatrimonio))
        {
            throw new EntradaInvalidaException("O código do patrimônio está inválido.");
        }

        if (CodigoPatrimonioJaExiste(codigoPatrimonio))
        {
            throw new RegistroDuplicadoException("Já existe um exemplar com esse código de patrimônio.");
        }

        return livro.AdicionarExemplar(codigoPatrimonio);
    }

    public void RemoverExemplar(Exemplar exemplar)
    {
        if (exemplar.Disponibilidade == Disponibilidade.Emprestado)
        {
            throw new RemocaoNaoPermitidaException("O exemplar possui um empréstimo ativo e não pode ser removido");
        }

        exemplar.Livro.RemoverExemplar(exemplar);
    }

    public List<Livro> BuscarLivros(string termo)
    {
        var resultado = new List<Livro>();

        if (string.IsNullOrWhiteSpace(termo))
        {
            throw new EntradaInvalidaException("O termo utilizado para buscar um livro é inválido.");
        }

        foreach (Livro livro in livros)
        {
            if (livro.Titulo.Contains(termo, StringComparison.OrdinalIgnoreCase)
    || livro.Autor.Contains(termo, StringComparison.OrdinalIgnoreCase)
    || livro.Isbn.Contains(termo, StringComparison.OrdinalIgnoreCase))
            {
                resultado.Add(livro);
            }
        }
        return resultado;
    }
}
