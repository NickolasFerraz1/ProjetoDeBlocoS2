namespace BibliotecaTP2.Dominio;

public class Professor : Membro
{


    public Professor(string nome, string matricula) : base(nome, matricula) { }


    public override int LimiteEmprestimos => Parametros.LimiteEmprestimosAtivos;
    public override int PrazoDias => Parametros.PrazoEmprestimoDias;

}