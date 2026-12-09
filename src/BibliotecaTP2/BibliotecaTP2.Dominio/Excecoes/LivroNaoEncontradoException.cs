using System;
using System.Collections.Generic;
using System.Text;

namespace BibliotecaTP2.Dominio.Excecoes;

public class LivroNaoEncontradoException : BibliotecaException
{
    public LivroNaoEncontradoException(string mensagem) : base(mensagem)
    {
    }
}
