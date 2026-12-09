using BibliotecaTP2.Dominio;
using BibliotecaTP2.Dominio.Excecoes;

Console.WriteLine(Parametros.MultaPorDia);

try
{
    throw new LimiteEmprestimosException("limite atingido");
}
catch (BibliotecaException e)
{
    Console.WriteLine(e.Message);
}
