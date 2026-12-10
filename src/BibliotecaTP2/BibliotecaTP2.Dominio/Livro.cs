using System;
using System.Collections.Generic;
using System.Text;
using BibliotecaTP2.Dominio.Enumeracoes;

namespace BibliotecaTP2.Dominio;

public class Livro
{
    private string titulo;
    private string autor;
    private string isbn;
    private readonly List<Exemplar> exemplares = new List<Exemplar>();

    public Livro(string titulo, string autor, string isbn)
    {
        this.titulo = titulo;
        this.autor = autor;
        this.isbn = isbn;
    }

    public string Titulo => this.titulo;
    public string Autor => this.autor;
    public string Isbn => this.isbn;
    public IReadOnlyList<Exemplar> Exemplares => this.exemplares;

    public void AtualizarDados(string titulo, string autor, string isbn)
    {
        this.titulo = titulo;
        this.autor = autor;
        this.isbn = isbn;
    }

    public Exemplar AdicionarExemplar(string codigoPatrimonio)
    {
        Exemplar exemplar = new Exemplar(this, codigoPatrimonio);
        this.exemplares.Add(exemplar);
        return exemplar;
    }

    public void RemoverExemplar(Exemplar exemplar)
    {
        this.exemplares.Remove(exemplar);
    }

    public bool PossuiExemplares()
    {
        return (this.exemplares.Count() != 0);
    }

    public bool PossuiExemplarEmprestado()
    {
        foreach (Exemplar exemplar in exemplares)
        {
            if (exemplar.Disponibilidade == Disponibilidade.Emprestado)
            {
                return true;
            }
        }
        return false;
    }

    public bool TodosExemplaresDisponiveis()
    {
        foreach (Exemplar exemplar in exemplares)
        {
            if (exemplar.Disponibilidade != Disponibilidade.Disponivel)
            {
                return false;
            }
        }
        return true;
    }

    public int ContarExemplaresDisponiveis()
    {
        int contador = 0;
        foreach (Exemplar exemplar in exemplares)
        {
            if (exemplar.Disponibilidade == Disponibilidade.Disponivel)
            {
                contador++;
            }
        }
        return contador;
    }
}
