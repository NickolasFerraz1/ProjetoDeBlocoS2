using System;
using System.Collections.Generic;
using System.Text;

namespace BibliotecaTP2.Dominio.Excecoes;

public class ExemplarIndisponivelException : BibliotecaException
{
    public ExemplarIndisponivelException(string mensagem) : base(mensagem)
    {
    }
}
