using System;
using System.Collections.Generic;
using System.Text;
using BibliotecaTP2.Dominio.Enumeracoes;

namespace BibliotecaTP2.Dominio;

public class Reserva
{
    private readonly int codigo;
    private readonly DateTime dataReserva;
    private SituacaoReserva situacao;
    private readonly Livro livro;
    private readonly Membro membro;

    public Reserva(int codigo, Livro livro, Membro membro, DateTime dataReserva)
    {
        this.codigo = codigo;
        this.livro = livro;
        this.membro = membro;
        this.dataReserva = dataReserva;
        this.situacao = SituacaoReserva.Ativa;
    }

    public int Codigo => this.codigo;
    public DateTime DataReserva => this.dataReserva;
    public SituacaoReserva Situacao => this.situacao;
    public Livro Livro => this.livro;
    public Membro Membro => this.membro;

    public bool EstaAtiva => this.situacao == SituacaoReserva.Ativa;

    public void Atender()
    {
        this.situacao = SituacaoReserva.Atendida;
    }

    public void Cancelar()
    {
        this.situacao = SituacaoReserva.Cancelada;
    }
}
