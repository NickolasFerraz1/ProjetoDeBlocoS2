using System;
using System.Collections.Generic;
using System.Text;

namespace BibliotecaTP2.Dominio.Excecoes;

public class RegistroDuplicadoException : BibliotecaException
{
    public RegistroDuplicadoException(string mensagem) : base(mensagem)
    {
    }
}
