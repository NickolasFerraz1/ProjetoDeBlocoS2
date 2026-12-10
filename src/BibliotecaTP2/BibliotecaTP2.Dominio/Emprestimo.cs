using System;
using System.Collections.Generic;
using System.Text;

namespace BibliotecaTP2.Dominio;

public class Emprestimo
{
    private readonly int codigo;
    private readonly DateTime dataRetirada;
    private readonly DateTime dataPrevistaDevolucao;
    private DateTime? dataEfetivaDevolucao;
    private readonly Membro membro;
    private readonly Exemplar exemplar;

    public Emprestimo(int codigo, Exemplar exemplar, Membro membro, DateTime dataRetirada)
    {
        this.codigo = codigo;
        this.exemplar = exemplar;
        this.membro = membro;
        this.dataRetirada = dataRetirada;
        this.dataPrevistaDevolucao = dataRetirada.AddDays(membro.PrazoDias);
    }

    public int Codigo => this.codigo;
    public DateTime DataRetirada => this.dataRetirada;
    public DateTime DataPrevistaDevolucao => this.dataPrevistaDevolucao;
    public DateTime? DataEfetivaDevolucao => this.dataEfetivaDevolucao;
    public Membro Membro => this.membro;
    public Exemplar Exemplar => this.exemplar;

    public bool EstaAtivo => dataEfetivaDevolucao == null;

    public void Encerrar(DateTime dataEfetiva)
    {
        this.dataEfetivaDevolucao = dataEfetiva;
    }

    public int CalcularDiasAtraso()
    {
        if (dataEfetivaDevolucao == null || dataEfetivaDevolucao <= dataPrevistaDevolucao)
        {
            return 0;
        } else
        {
            int dias = (dataEfetivaDevolucao.Value.Date - dataPrevistaDevolucao.Date).Days;
            return dias;
        }
    }
}
