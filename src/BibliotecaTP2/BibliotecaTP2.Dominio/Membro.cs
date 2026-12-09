using System;

namespace BibliotecaTP2.Dominio;

public abstract class Membro
{
    private string nome;
    private readonly string matricula;


    public string Nome => nome;
    public string Matricula => matricula;


    protected Membro(string nome, string matricula)
    {
        this.nome = nome;
        this.matricula = matricula;
    }


    public void AlterarNome(string nome)
    {
        this.nome = nome;
    }


    public bool EhCadastroValido()
    {
        return !string.IsNullOrWhiteSpace(this.nome) && !string.IsNullOrWhiteSpace(this.matricula);
    }


    public abstract int LimiteEmprestimos { get; }
    public abstract int PrazoDias { get; }


}