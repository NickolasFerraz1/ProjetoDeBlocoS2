using System;
using System.Collections.Generic;
using System.Text;

namespace BibliotecaTP2.Dominio.Excecoes;

public class SemEmprestimoAtivoException : BibliotecaException
{
    public SemEmprestimoAtivoException(string mensagem) : base(mensagem)
    {
    }
}
