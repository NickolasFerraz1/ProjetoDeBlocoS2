using System;
namespace BibliotecaTP2.Dominio;

public class Aluno : Membro
{


    public Aluno(string nome, string matricula) : base(nome, matricula) { }


    public override int LimiteEmprestimos => Parametros.LimiteEmprestimosAtivos;
    public override int PrazoDias => Parametros.PrazoEmprestimoDias;

}