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
        if (!livros.Contains(livro))
        {
            throw new LivroNaoEncontradoException("Livro não encontrado");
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

    //==== EMPRÉSTIMOS E DEVOLUÇÕES ====
    public int ContarEmprestimosAtivos(Membro membro)
    {
        int total = 0;
        foreach(Emprestimo emprestimo in emprestimos)
        {
            if(emprestimo.Membro == membro && emprestimo.EstaAtivo)
            {
                total++;
            }
        }
        return total;
    }

    public Emprestimo LocalizarEmprestimoAtivo(Exemplar exemplar)
    {
        foreach (Emprestimo emprestimo in emprestimos)
        {
            if(emprestimo.Exemplar == exemplar && emprestimo.EstaAtivo)
            {
                return emprestimo;
            }
        }
        throw new SemEmprestimoAtivoException("O exemplar não possui empréstimo ativo.");
    }

    public Reserva? BuscarReservaAtiva(Membro membro, Livro livro)
    {
        foreach(Reserva reserva in reservas)
        {
            if(reserva.Membro == membro && reserva.Livro == livro && reserva.EstaAtiva)
            {
                return reserva;
            }
        }
        return null;
    }

    public Reserva? ReservaAtivaMaisAntiga(Livro livro)
    {
        Reserva? maisAntiga = null;
        foreach (Reserva reserva in reservas)
        {
            if (reserva.Livro == livro && reserva.EstaAtiva)
            {
                if (maisAntiga == null || reserva.DataReserva < maisAntiga.DataReserva)
                {
                    maisAntiga = reserva;
                }
            }
        }
        return maisAntiga;
    }

    public Emprestimo RegistrarEmprestimo(string matricula, string codigoPatrimonio, DateTime dataRetirada)
    {
        
        Membro membro = BuscarMembro(matricula);
        if (!membro.EhCadastroValido())
        {
            throw new MembroInvalidoException("O membro não possui cadastro válido");
        } 
        if(ContarEmprestimosAtivos(membro) >= membro.LimiteEmprestimos)
        {
            throw new LimiteEmprestimosException("O Limite de Empréstimos ja foi atingido");
        }
        Exemplar exemplar = BuscarExemplar(codigoPatrimonio);
        if(exemplar.Disponibilidade == Disponibilidade.Emprestado)
        {
            throw new ExemplarIndisponivelException("Exemplar já emprestado");

        } 
        if(exemplar.EstadoConservacao != EstadoConservacao.Bom)
        {
            throw new ExemplarIndisponivelException("O exemplar está Danificado ou Indisponível e não pode ser emprestado até ser regularizado.");
        }

        
        Emprestimo emprestimo = new Emprestimo(proximoCodigoEmprestimo++, exemplar, membro, dataRetirada);
        
        emprestimos.Add(emprestimo);

        exemplar.MarcarEmprestado();
       
        Reserva? reserva = BuscarReservaAtiva(membro, exemplar.Livro);
        if (reserva != null)
        {
            reserva.Atender();
        }
        
        return emprestimo;
    }

    public Multa? RegistrarDevolucao(string codigoPatrimonio, DateTime dataDevolucao)
    {
        // --- VERIFICAÇÕES ---
        Exemplar exemplar = BuscarExemplar(codigoPatrimonio);
        Emprestimo emprestimo = LocalizarEmprestimoAtivo(exemplar);
        if(dataDevolucao < emprestimo.DataRetirada)
        {
            throw new EntradaInvalidaException("A data de devolução não pode ser antes da data de retirada");
        }

        // --- ALTERAÇÕES ---
        emprestimo.Encerrar(dataDevolucao);
        exemplar.MarcarDisponivel();
        int dias = emprestimo.CalcularDiasAtraso();
        if (dias > 0) {
            Multa multa = new Multa(proximoCodigoMulta++, emprestimo.Membro, emprestimo, dias);
            multas.Add(multa);
            return multa;
        }
        return null;
    }

    private bool MembroTemExemplarEmprestado(Membro membro, Livro livro)
    {
        foreach(Emprestimo emprestimo in emprestimos)
        {
            if(emprestimo.Membro == membro && emprestimo.EstaAtivo && emprestimo.Exemplar.Livro == livro)
            {
                return true;
            }
        }
        return false;
    }

    public Reserva RealizarReserva(string matricula, Livro livro, DateTime dataReserva)
    {
        if (!livros.Contains(livro))
        {
            throw new LivroNaoEncontradoException("O Livro não foi encontrado");
        }
        Membro membro = BuscarMembro(matricula);
        if (!membro.EhCadastroValido())
        {
            throw new MembroInvalidoException("O membro não possui cadastro válido.");
        }
        if (!livro.PossuiExemplarEmprestado())
        {
            throw new ReservaNaoPermitidaException("Não é possível realizar a reserva pois todos os exemplares estão disponíveis");
        }
        if(BuscarReservaAtiva(membro, livro) != null)
        {
            throw new ReservaNaoPermitidaException("Não é possível realizar uma reserva duplicada");
        }
        if(MembroTemExemplarEmprestado(membro, livro))
        {
            throw new ReservaNaoPermitidaException("O membro ja possui esse livro emprestado");
        }
        Reserva reserva = new Reserva(proximoCodigoReserva++, livro, membro, dataReserva);
        reservas.Add(reserva);
        return reserva;
    }

    public void CancelarReserva(int codigo)
    {
        Reserva? reserva = null;
        foreach (Reserva r in reservas)
        {
            if (r.Codigo == codigo)
            {
                reserva = r;
            }
        }
        if (reserva == null) { 
            throw new EntradaInvalidaException("Reserva não encontrada"); 
        }
        if (!reserva.EstaAtiva) {
            throw new EntradaInvalidaException("Só é possível cancelar reservas ativas (esta já foi atendida ou cancelada)."); 
        }
        reserva.Cancelar();
    }

    public Multa BuscarMulta(int codigo)
    {
        foreach(Multa multa in multas)
        {
            if (multa.Codigo == codigo){ 
                return multa;
            }
        }
        throw new EntradaInvalidaException("Multa não encontrada");
    }

    public void RegistrarPagamentoMulta(int codigo)
    {
        Multa multa = BuscarMulta(codigo);
        if(multa.Situacao == SituacaoMulta.Paga)
        {
            throw new EntradaInvalidaException("A multa ja está paga");
        }
        multa.MarcarComoPaga();
    }

}
