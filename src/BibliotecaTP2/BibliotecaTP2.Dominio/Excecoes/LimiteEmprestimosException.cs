using System;
using System.Collections.Generic;
using System.Text;

namespace BibliotecaTP2.Dominio.Excecoes;

public class LimiteEmprestimosException : BibliotecaException
{
    public LimiteEmprestimosException(string mensagem) : base(mensagem)
    {
    }
}
