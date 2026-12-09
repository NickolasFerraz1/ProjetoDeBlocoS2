using System;
using System.Collections.Generic;
using System.Text;

namespace BibliotecaTP2.Dominio.Excecoes;

public class EntradaInvalidaException : BibliotecaException
{
    public EntradaInvalidaException(string mensagem) : base(mensagem)
    {
    }
}
