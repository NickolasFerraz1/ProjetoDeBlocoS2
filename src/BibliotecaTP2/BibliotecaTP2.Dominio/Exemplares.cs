using BibliotecaTP2.Dominio.Enumeracoes;

namespace BibliotecaTP2.Dominio;

public class Exemplar
{
    private readonly Livro livro;
    private readonly string codigoPatrimonio;
    private EstadoConservacao estadoConservacao;
    private Disponibilidade disponibilidade;

    internal Exemplar(Livro livro, string codigoPatrimonio)
    {
        this.livro = livro;
        this.codigoPatrimonio = codigoPatrimonio;
        this.estadoConservacao = EstadoConservacao.Bom;
        this.disponibilidade = Disponibilidade.Disponivel;

    }

    public Livro Livro => this.livro;
    public string CodigoPatrimonio => this.codigoPatrimonio;
    public EstadoConservacao EstadoConservacao => this.estadoConservacao;
    public Disponibilidade Disponibilidade => this.disponibilidade;

    public bool PodeSerEmprestado()
    {
        return (this.disponibilidade == Disponibilidade.Disponivel && this.estadoConservacao == EstadoConservacao.Bom);
    }

    public void MarcarEmprestado()
    {
        this.disponibilidade = Disponibilidade.Emprestado;
    }
    public void MarcarDisponivel()
    {
        this.disponibilidade = Disponibilidade.Disponivel;
    }

    public void AlterarEstado(EstadoConservacao novoEstado)
    {
        this.estadoConservacao = novoEstado;
    }
}