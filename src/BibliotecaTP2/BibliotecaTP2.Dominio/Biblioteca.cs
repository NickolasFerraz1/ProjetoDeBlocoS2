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
}
