using System;
using System.Collections.Generic;
using System.Text;

using BibliotecaTP2.Dominio.Enumeracoes;

namespace BibliotecaTP2.Dominio;

public class Multa
{
    private readonly int codigo;
    private readonly decimal valor;
    private SituacaoMulta situacao;
    private Membro membro;
    private Emprestimo emprestimo;

    public Multa(int codigo, Membro membro, Emprestimo emprestimo, int diasAtraso)
    {
        this.codigo = codigo;
        this.membro = membro;
        this.emprestimo = emprestimo;
        this.valor = CalcularValor(diasAtraso);
        this.situacao = SituacaoMulta.Pendente;
    }

    public int Codigo => this.codigo;
    public decimal Valor => this.valor;
    public SituacaoMulta Situacao => this.situacao;
    public Membro Membro => this.membro;
    public Emprestimo Emprestimo => this.emprestimo;

    public static decimal CalcularValor(int diasAtraso)
    {
        if(diasAtraso <= 0)
        {
            return 0;
        }

        decimal multaPorDia = Parametros.MultaPorDia;
        decimal teto = Parametros.TetoMulta;
        decimal valor = diasAtraso * multaPorDia;


        if (valor < teto)
        {
            return valor;
        }
        return teto;
    }

    public void MarcarComoPaga()
    {
        this.situacao = SituacaoMulta.Paga;
    }

}
