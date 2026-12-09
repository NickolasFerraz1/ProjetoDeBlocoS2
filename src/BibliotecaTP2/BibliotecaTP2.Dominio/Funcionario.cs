namespace BibliotecaTP2.Dominio;

public class Funcionario : Membro
{


    public Funcionario(string nome, string matricula) : base(nome, matricula) { }


    public override int LimiteEmprestimos => Parametros.LimiteEmprestimosAtivos;
    public override int PrazoDias => Parametros.PrazoEmprestimoDias;

}