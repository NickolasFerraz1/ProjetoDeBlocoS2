using System;
using System.Collections.Generic;
using System.Text;

namespace BibliotecaTP2.Dominio.Excecoes;

public class ReservaNaoPermitidaException : BibliotecaException
{
    public ReservaNaoPermitidaException(string mensagem) : base(mensagem)
    {
    }
}
