using System;
using System.Collections.Generic;
using System.Text;

namespace BibliotecaTP2.Dominio.Excecoes;

public class MembroInvalidoException : BibliotecaException
{
    public MembroInvalidoException(string mensagem) : base(mensagem)
    {
    }
}
