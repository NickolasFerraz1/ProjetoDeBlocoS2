using BibliotecaTP2.Dominio;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;
using BibliotecaTP2.Dominio.Excecoes;
using BibliotecaTP2.Dominio.Enumeracoes;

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
            Console.WriteLine("1. Registrar empréstimo");
            Console.WriteLine("2. Registrar devolução");
            Console.WriteLine("3. Consultar empréstimos");
            Console.WriteLine("4. Consultar multas");
            Console.WriteLine("5. Pagar multa");
            Console.WriteLine("6. Gerenciar reservas");
            Console.WriteLine("7. Alterar estado exemplar");
            Console.WriteLine("0. Voltar");
            int opcao = LerInteiro("Escolha uma opção: ");
            if(opcao == 0)
            {
                return;
            }
            try
            {
                switch (opcao)
                {
                    case 1:
                        RegistrarEmprestimo();
                        break;
                    case 2:
                        RegistrarDevolucao();
                        break;
                    case 3: 
                        ConsultarEmprestimos(); 
                        break;
                    case 4: 
                        ConsultarMultas(); 
                        break;
                    case 5: 
                        PagarMulta(); 
                        break;
                    case 6: 
                        GerenciarReservas(); 
                        break;
                    case 7: 
                        AlterarEstadoExemplar(); 
                        break;
                    default:
                        Console.WriteLine("Opção inválida.");
                        break;
                }
            }
            catch (BibliotecaException ex) { 
                Console.WriteLine("Não foi possível concluir: " + ex.Message); 
            }
        }
    }

    private void MenuMembro()
    {
        while (true)
        {
            Console.WriteLine();
            Console.WriteLine("=== Menu do Membro ===");
            Console.WriteLine("1. Consultar acervo");
            Console.WriteLine("2. Verificar disponibilidade de livro");
            Console.WriteLine("3. Realizar reserva");
            Console.WriteLine("0. Voltar");
            int opcao = LerInteiro("Escolha uma opção: ");
            if (opcao == 0)
            {
                return;
            }
            try
            {
                switch (opcao)
                {
                    case 1:
                        ConsultarAcervo();
                        break;
                    case 2:
                        VerificarDisponibilidade();
                        break;
                    case 3:
                        RealizarReserva();
                        break;
                    default:
                        Console.WriteLine("Opção inválida.");
                        break;
                }
                   
           }
           catch (BibliotecaException ex)
            {
                Console.WriteLine("Não foi possível concluir: " + ex.Message);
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
    private static void MostrarLivro(Livro livro)
    {
        Console.WriteLine($"Título: {livro.Titulo}");
        Console.WriteLine($"Autor: {livro.Autor}");
        Console.WriteLine($"ISBN: {livro.Isbn}");
        Console.WriteLine($"Exemplares disponíveis: {livro.ContarExemplaresDisponiveis()} de {livro.Exemplares.Count}");
    }
    private Livro? EscolherLivro()
    {
        string termo = LerTexto("Buscar livro (título, autor ou ISBN): ");
        List<Livro> encontrados = biblioteca.BuscarLivros(termo);
        if(encontrados.Count == 0)
        {
            Console.WriteLine("Nenhum livro encontrado."); 
            return null;
        }
        if(encontrados.Count == 1)
        {
            return encontrados[0];
        } 
        for (int i = 0; i < encontrados.Count; i++)
        {
            Console.WriteLine($"{i + 1}. {encontrados[i].Titulo} - {encontrados[i].Autor}");
        }
        while (true)
        {
            int escolha = LerInteiro("Escolha o número do livro: ");
            if (escolha >= 1 && escolha <= encontrados.Count)
            {
                return encontrados[escolha - 1];
            }
            Console.WriteLine("Número fora da lista.");
        }
    }

    private void ConsultarAcervo()
    {
        string termo = LerTexto("Buscar livro (título, autor ou ISBN): ");
        List<Livro> encontrados = biblioteca.BuscarLivros(termo);
        if(encontrados.Count == 0)
        {
            Console.WriteLine("Nenhum livro encontrado.");
        }
        else
        {
            foreach (Livro livro in encontrados) {
                MostrarLivro(livro); Console.WriteLine();
            }
        }
        
    }

    private void VerificarDisponibilidade()
    {
        Livro? livro = EscolherLivro();
        if(livro == null)
        {
            return;
        }
        MostrarLivro(livro);
        if(livro.ContarExemplaresDisponiveis() > 0)
        {
            Console.WriteLine("Há exemplares disponíveis para empréstimo.");
        }
        else
        {
            Console.WriteLine("Todos os exemplares estão emprestados (ou indisponíveis).");
        }
    }
    private void RealizarReserva()
    {
        string matricula = LerTexto("Matrícula: ");
        Membro membro = biblioteca.BuscarMembro(matricula);
        Console.WriteLine($"Membro: {membro.Nome}");
        Livro? livro = EscolherLivro();
        if(livro == null)
        {
            return;
        }
        MostrarLivro(livro);
        if(!Confirmar("Confirmar a reserva deste livro?"))
        {
            Console.WriteLine("Reserva não realizada."); 
            return;
        } 
        Reserva reserva = biblioteca.RealizarReserva(matricula, livro, DateTime.Today);
        Console.WriteLine($"Reserva nº {reserva.Codigo} realizada com sucesso em {reserva.DataReserva:dd/MM/yyyy}.");
    }

    private static void MostrarExemplar(Exemplar exemplar)
    {
        Console.WriteLine($"Código de patrimônio: {exemplar.CodigoPatrimonio}");
        Console.WriteLine($"Livro: {exemplar.Livro.Titulo}");
        Console.WriteLine($"Estado de conservação: {exemplar.EstadoConservacao}");
        Console.WriteLine($"Disponibilidade: {exemplar.Disponibilidade}");
    }

    private void RegistrarEmprestimo()
    {
        string matricula = LerTexto("Matrícula do membro: ");
        Membro membro = biblioteca.BuscarMembro(matricula);

        Console.WriteLine($"Nome: {membro.Nome}");
        Console.WriteLine($"Matrícula: {membro.Matricula}");
        Console.WriteLine($"Tipo: {membro.GetType().Name}");
        if(!Confirmar("Confirma o membro?"))
        {
            Console.WriteLine("Empréstimo cancelado."); 
            return;
        } 
        string codigo = LerTexto("Código de patrimônio do exemplar: ");
        Exemplar exemplar = biblioteca.BuscarExemplar(codigo);   
        MostrarExemplar(exemplar);
        if(!Confirmar("Confirma o exemplar?"))
        {
            Console.WriteLine("Empréstimo cancelado.");
            return;
        } 
        DateTime dataRetirada = LerData("Data de retirada (Enter = hoje): ");
        Emprestimo emprestimo = biblioteca.RegistrarEmprestimo(matricula, codigo, dataRetirada);
        Console.WriteLine($"Empréstimo nº {emprestimo.Codigo} registrado com sucesso. Prazo de devolução: {emprestimo.DataPrevistaDevolucao:dd/MM/yyyy}.");
    }

    private void RegistrarDevolucao()
    {
        string codigo = LerTexto("Código de patrimônio do exemplar devolvido: ");
        Exemplar exemplar = biblioteca.BuscarExemplar(codigo);
        Emprestimo emprestimo = biblioteca.LocalizarEmprestimoAtivo(exemplar);       
        Console.WriteLine($"Membro ({emprestimo.Membro.Nome}), Retirada ({emprestimo.DataRetirada:dd/MM/yyyy}), Prazo ({emprestimo.DataPrevistaDevolucao:dd/MM/yyyy})");
        if(!Confirmar("Confirma os dados do empréstimo?"))
        {
            Console.WriteLine("Devolução cancelada."); 
            return;
        } 
        DateTime dataDevolucao = LerData("Data de devolução (Enter = hoje): ");
        int dano = 0;
        if(Confirmar("O exemplar foi devolvido com dano?"))
        {
            while (dano != 1 && dano != 2) { dano = LerInteiro("1. Danificado  2. Indisponível - escolha: "); }
        }
        
        Multa? multa = biblioteca.RegistrarDevolucao(codigo, dataDevolucao);
        if(dano == 1)
        {
            exemplar.AlterarEstado(EstadoConservacao.Danificado);
        } 
        else if (dano == 2)
        {
            exemplar.AlterarEstado(EstadoConservacao.Indisponivel);
        } 
        
        if (multa != null)
        {
            int dias = emprestimo.CalcularDiasAtraso();
            Console.WriteLine($"Devolução em atraso: {dias} dia(s). Multa nº {multa.Codigo} de R$ {multa.Valor:F2} registrada.");
        }
        
        Reserva? reserva = biblioteca.ReservaAtivaMaisAntiga(exemplar.Livro);
        if (reserva != null) {
            Console.WriteLine($"Reserva ativa mais antiga deste livro: nº {reserva.Codigo}, {reserva.Membro.Nome} (em {reserva.DataReserva:dd/MM/yyyy}).");
        }
        Console.WriteLine("Devolução registrada com sucesso.");
    }

    private void ConsultarEmprestimos()
    {
        List<Emprestimo> lista = biblioteca.ListarEmprestimos();
        if(lista.Count == 0){
            Console.WriteLine("Nenhum empréstimo registrado.");
            return;
         }
        foreach (Emprestimo e in lista)
        {
            string situacao = e.EstaAtivo ? "Ativo" : $"Devolvido em {e.DataEfetivaDevolucao:dd/MM/yyyy}";
            Console.WriteLine($"Nº {e.Codigo} | {e.Membro.Nome} | {e.Exemplar.Livro.Titulo} ({e.Exemplar.CodigoPatrimonio}) | Retirada: {e.DataRetirada:dd/MM/yyyy} | Prazo: {e.DataPrevistaDevolucao:dd/MM/yyyy} | {situacao}");
        }
    }

    private void ConsultarMultas()
    {
        List<Multa> lista = biblioteca.ListarMultas();
        if(lista.Count == 0)
        {
            Console.WriteLine("Nenhuma multa registrada.");
            return;
        }
        foreach(Multa multa in lista)
        {
            Console.WriteLine($"Nº {multa.Codigo}, membro: {multa.Membro.Nome}, valor: {multa.Valor:F2}, situação: {multa.Situacao}");
        }
    }

    private void PagarMulta()
    {
        int codigo = LerInteiro("Código da multa: ");
        Multa multa = biblioteca.BuscarMulta(codigo);
        Console.WriteLine($"Nº {multa.Codigo}, membro: {multa.Membro.Nome}, valor: {multa.Valor:F2}, situação: {multa.Situacao}");
        
        if (!Confirmar("Confirma o pagamento?")) {
            Console.WriteLine("Pagamento cancelado."); 
            return; 
        }
        biblioteca.RegistrarPagamentoMulta(codigo);
        Console.WriteLine("Multa paga com sucesso!");
    }

    private void GerenciarReservas()
    {
        List<Reserva> lista = biblioteca.ListarReservas();
        if(lista.Count == 0)
        {
            Console.WriteLine("Nenhuma reserva registrada.");
            return;
        }
        foreach(Reserva reserva in lista)
        {
            Console.WriteLine($"Nº {reserva.Codigo}, membro: {reserva.Membro.Nome}, livro: {reserva.Livro.Titulo}, data: {reserva.DataReserva:dd/MM/yyyy}, situação: {reserva.Situacao}");
        }
        if (!Confirmar("Deseja cancelar alguma reserva?")) return;
        int codigo = LerInteiro("Código da reserva a cancelar: ");
        biblioteca.CancelarReserva(codigo);
        Console.WriteLine("Reserva cancelada!");
    }

    private void AlterarEstadoExemplar()
    {
        string codigo = LerTexto("Código de patrimônio do exemplar: ");
        Exemplar exemplar = biblioteca.BuscarExemplar(codigo);
        MostrarExemplar(exemplar);
        int opcao = 0;
        while (opcao < 1 || opcao > 3) { 
            opcao = LerInteiro("1. Bom  2. Danificado  3. Indisponível - escolha: "); 
        }
        EstadoConservacao novoEstado;
        switch (opcao)
        {
            case 1:
                novoEstado = EstadoConservacao.Bom;
                break;
            case 2:
                novoEstado = EstadoConservacao.Danificado;
                break;
            case 3:
                novoEstado = EstadoConservacao.Indisponivel;
                break;
            default:
                novoEstado = EstadoConservacao.Indisponivel;
                break;
        }
        
        if (!Confirmar("Confirma a alteração?")) { 
            Console.WriteLine("Alteração cancelada."); 
            return; 
        }
        exemplar.AlterarEstado(novoEstado);
        Console.WriteLine("Estado do exemplar alterado com sucesso.");
    }
}
