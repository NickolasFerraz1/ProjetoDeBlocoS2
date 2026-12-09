using System;
using System.Collections.Generic;
using System.Text;

namespace BibliotecaTP2.Dominio.Excecoes;

public class ExemplarNaoEncontradoException : BibliotecaException
{
    public ExemplarNaoEncontradoException(string mensagem) : base(mensagem)
    {
    }
}
