using System;
using System.Collections.Generic;
using System.Text;

namespace BibliotecaTP2.Dominio.Excecoes;

public class BibliotecaException : Exception
{
    public BibliotecaException(string mensagem) : base(mensagem)
    {
    }
}
