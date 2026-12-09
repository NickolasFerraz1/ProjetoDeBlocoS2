using System;
using System.Collections.Generic;
using System.Text;

namespace BibliotecaTP2.Dominio.Excecoes;

public class RemocaoNaoPermitidaException : BibliotecaException
{
    public RemocaoNaoPermitidaException(string mensagem) : base(mensagem)
    {
    }
}
