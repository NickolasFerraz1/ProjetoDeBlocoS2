using BibliotecaTP2.Dominio;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;

namespace BibliotecaTP2.App;

public class Menu
{
    private readonly Biblioteca biblioteca;
    
    public Menu(Biblioteca biblioteca)
    {
        this.biblioteca = biblioteca;
    }

    private static string LerTexto(string pergunta)
    {
        Console.Write(pergunta);
        string? entrada = Console.ReadLine();
        return (entrada ?? "").Trim();
    }

    private static int LerInteiro(string pergunta)
    {
        while (true)
        {
            Console.Write(pergunta);
            string? entrada = Console.ReadLine();
            if (int.TryParse(entrada, out int numero))
            {
                return numero;
            }
            Console.WriteLine("Digite um número válido.");
        }
    }
    private static DateTime LerData(string pergunta)
    {
        while (true)
        {
            Console.Write(pergunta);
            string? entrada = Console.ReadLine();

            if (string.IsNullOrWhiteSpace(entrada))
            {
                return DateTime.Today;
            }

            if (DateTime.TryParseExact(entrada.Trim(), "dd/MM/yyyy",
                CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime data))
            {
                return data;
            }

            Console.WriteLine("Data inválida. Use o formato dd/MM/aaaa.");
        }
    }

    private static bool Confirmar(string pergunta)
    {
        while (true)
        {
            Console.Write(pergunta + " (s/n): ");
            string resposta = (Console.ReadLine() ?? "").Trim().ToLower();

            if (resposta == "s")
            {
                return true;
            }
            if (resposta == "n")
            {
                return false;
            }

            Console.WriteLine("Responda com s ou n.");
        }
    }

    private static void Pausar()
    {
        Console.WriteLine("Pressione Enter para continuar...");
        Console.ReadLine();
    }

    private void MenuBibliotecario()
    {
        while (true)
        {
            Console.WriteLine();
            Console.WriteLine("=== Menu do Bibliotecário ===");
            Console.WriteLine("0. Voltar");
            int opcao = LerInteiro("Escolha uma opção: ");
            if(opcao == 0)
            {
                return;
            }
            else
            {
                Console.WriteLine("Opção inválida.");
            }
        }
    }

    private void MenuMembro()
    {
        while (true)
        {
            Console.WriteLine();
            Console.WriteLine("=== Menu do Membro ===");
            Console.WriteLine("0. Voltar");
            int opcao = LerInteiro("Escolha uma opção: ");
            if (opcao == 0)
            {
                return;
            }
            else
            {
                Console.WriteLine("Opção inválida.");
            }
        }
    }

    public void Executar()
    {
        while (true)
        {
            Console.WriteLine();
            Console.WriteLine("=== Sistema de Gestão de Biblioteca Universitária ===");
            Console.WriteLine("Perfil:");
            Console.WriteLine("1. Bibliotecário");
            Console.WriteLine("2. Membro");
            Console.WriteLine("0. Sair");
            int opcao = LerInteiro("Escolha uma opção: ");
            switch (opcao)
            {
                case 1:
                    MenuBibliotecario();
                    break;
                case 2:  
                    MenuMembro(); 
                    break;
                case 0: 
                    return;
                default: 
                    Console.WriteLine("Opção inválida."); 
                    break;
            }
        }
    }
}
