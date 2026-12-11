// Programa de teste TEMPORARIO do dominio (BibliotecaTP2.Dominio).
// Gerado pela IA para testar as regras de negocio da Biblioteca, que foram implementadas por mim.
// Nao faz parte do projeto entregue: para usar, copie este arquivo por cima de
// src/BibliotecaTP2/BibliotecaTP2.App/Program.cs, rode e depois desfaça a troca:
//   dotnet run --project src/BibliotecaTP2/BibliotecaTP2.App
//   git checkout -- src/BibliotecaTP2/BibliotecaTP2.App/Program.cs
// Chama a Biblioteca direto (sem Menu) e compara o resultado de cada regra.

using BibliotecaTP2.Dominio;
using BibliotecaTP2.Dominio.Enumeracoes;
using BibliotecaTP2.Dominio.Excecoes;

int ok = 0;
int falhas = 0;

void Verificar(bool condicao, string nome)
{
    if (condicao)
    {
        ok++;
    }
    else
    {
        falhas++;
        Console.WriteLine("FALHOU: " + nome);
    }
}

// true se a acao lanca exatamente a excecao T (ou uma filha dela)
bool Lanca<T>(Action acao) where T : Exception
{
    try
    {
        acao();
    }
    catch (T)
    {
        return true;
    }
    catch (Exception)
    {
        return false;
    }
    return false;
}

// Biblioteca base: 3 membros, 3 livros, 5 exemplares
(Biblioteca b, Livro dom, Livro alg, Livro redes) Base()
{
    var b = new Biblioteca();
    b.CadastrarMembro(new Aluno("Ana Souza", "1001"));
    b.CadastrarMembro(new Professor("Carlos Lima", "2001"));
    b.CadastrarMembro(new Funcionario("Marta Dias", "3001"));
    var dom = new Livro("Dom Casmurro", "Machado de Assis", "978-0000000001");
    b.CadastrarLivro(dom);
    b.CadastrarExemplar(dom, "PAT-001");
    b.CadastrarExemplar(dom, "PAT-002");
    var alg = new Livro("Algoritmos", "Cormen", "978-0000000002");
    b.CadastrarLivro(alg);
    b.CadastrarExemplar(alg, "PAT-003");
    b.CadastrarExemplar(alg, "PAT-004");
    var redes = new Livro("Redes de Computadores", "Tanenbaum", "978-0000000003");
    b.CadastrarLivro(redes);
    b.CadastrarExemplar(redes, "PAT-005");
    return (b, dom, alg, redes);
}

DateTime d1 = new DateTime(2026, 12, 1);

// ===== 1. Membro, subclasses e Parametros =====
Console.WriteLine("== 1. Membro, subclasses e Parametros ==");
{
    Membro a = new Aluno("Ana", "1");
    Membro p = new Professor("Carlos", "2");
    Membro f = new Funcionario("Marta", "3");
    Verificar(a.LimiteEmprestimos == 3 && p.LimiteEmprestimos == 3 && f.LimiteEmprestimos == 3, "limite de emprestimos = 3 nos tres tipos");
    Verificar(a.PrazoDias == 14 && p.PrazoDias == 14 && f.PrazoDias == 14, "prazo = 14 dias nos tres tipos");
    Verificar(Parametros.PrazoEmprestimoDias == 14, "Parametros.PrazoEmprestimoDias");
    Verificar(Parametros.LimiteEmprestimosAtivos == 3, "Parametros.LimiteEmprestimosAtivos");
    Verificar(Parametros.MultaPorDia == 2.00m, "Parametros.MultaPorDia");
    Verificar(Parametros.TetoMulta == 50.00m, "Parametros.TetoMulta");
    Verificar(a.EhCadastroValido(), "cadastro valido");
    Verificar(!new Aluno("", "1").EhCadastroValido(), "nome vazio invalida o cadastro");
    Verificar(!new Aluno("Ana", "  ").EhCadastroValido(), "matricula em branco invalida o cadastro");
    a.AlterarNome("Ana Maria");
    Verificar(a.Nome == "Ana Maria", "AlterarNome");
}

// ===== 2. Multa.CalcularValor =====
Console.WriteLine("== 2. Multa.CalcularValor ==");
{
    Verificar(Multa.CalcularValor(0) == 0m, "0 dias = 0");
    Verificar(Multa.CalcularValor(-3) == 0m, "dias negativos = 0");
    Verificar(Multa.CalcularValor(1) == 2.00m, "1 dia = 2,00");
    Verificar(Multa.CalcularValor(6) == 12.00m, "6 dias = 12,00");
    Verificar(Multa.CalcularValor(24) == 48.00m, "24 dias = 48,00");
    Verificar(Multa.CalcularValor(25) == 50.00m, "25 dias = 50,00 (teto exato)");
    Verificar(Multa.CalcularValor(26) == 50.00m, "26 dias = teto");
    Verificar(Multa.CalcularValor(500) == 50.00m, "500 dias = teto");
}

// ===== 3. Exemplar, Livro, Emprestimo e Reserva isolados =====
Console.WriteLine("== 3. Exemplar, Livro, Emprestimo e Reserva ==");
{
    var livro = new Livro("Teste", "Autor", "111");
    Verificar(!livro.PossuiExemplares(), "livro novo sem exemplares");
    Verificar(livro.ContarExemplaresDisponiveis() == 0, "livro novo: 0 disponiveis");
    Verificar(livro.TodosExemplaresDisponiveis(), "livro sem exemplares: todos disponiveis (vazio)");
    Exemplar e1 = livro.AdicionarExemplar("X-1");
    Exemplar e2 = livro.AdicionarExemplar("X-2");
    Verificar(livro.PossuiExemplares() && livro.Exemplares.Count == 2, "dois exemplares adicionados");
    Verificar(e1.EstadoConservacao == EstadoConservacao.Bom && e1.Disponibilidade == Disponibilidade.Disponivel, "exemplar novo: Bom e Disponivel");
    Verificar(e1.PodeSerEmprestado(), "exemplar novo pode ser emprestado");
    Verificar(e1.Livro == livro, "exemplar aponta para o livro");
    e1.MarcarEmprestado();
    Verificar(e1.Disponibilidade == Disponibilidade.Emprestado && !e1.PodeSerEmprestado(), "emprestado nao pode ser emprestado");
    Verificar(livro.PossuiExemplarEmprestado(), "livro tem exemplar emprestado");
    Verificar(!livro.TodosExemplaresDisponiveis(), "nem todos disponiveis");
    Verificar(livro.ContarExemplaresDisponiveis() == 1, "1 disponivel");
    e1.MarcarDisponivel();
    Verificar(e1.PodeSerEmprestado() && !livro.PossuiExemplarEmprestado(), "devolvido volta a ser emprestavel");
    e2.AlterarEstado(EstadoConservacao.Danificado);
    Verificar(e2.EstadoConservacao == EstadoConservacao.Danificado && !e2.PodeSerEmprestado(), "Danificado nao pode ser emprestado");
    e2.AlterarEstado(EstadoConservacao.Indisponivel);
    Verificar(!e2.PodeSerEmprestado(), "Indisponivel nao pode ser emprestado");
    e2.AlterarEstado(EstadoConservacao.Bom);
    Verificar(e2.PodeSerEmprestado(), "regularizado volta a Bom");
    livro.RemoverExemplar(e2);
    Verificar(livro.Exemplares.Count == 1, "RemoverExemplar do livro");

    var ana = new Aluno("Ana", "1");
    var emp = new Emprestimo(1, e1, ana, d1);
    Verificar(emp.DataPrevistaDevolucao == d1.AddDays(14), "prazo = retirada + 14");
    Verificar(emp.EstaAtivo && emp.DataEfetivaDevolucao == null, "emprestimo novo esta ativo");
    Verificar(emp.CalcularDiasAtraso() == 0, "ativo: 0 dias de atraso");
    emp.Encerrar(d1.AddDays(14));
    Verificar(!emp.EstaAtivo && emp.CalcularDiasAtraso() == 0, "devolucao no ultimo dia: sem atraso");
    var emp2 = new Emprestimo(2, e1, ana, d1);
    emp2.Encerrar(d1.AddDays(15));
    Verificar(emp2.CalcularDiasAtraso() == 1, "um dia depois do prazo: 1 dia de atraso");
    var emp3 = new Emprestimo(3, e1, ana, d1);
    emp3.Encerrar(d1.AddDays(10));
    Verificar(emp3.CalcularDiasAtraso() == 0, "devolucao antes do prazo: sem atraso");

    var res = new Reserva(1, livro, ana, d1);
    Verificar(res.EstaAtiva && res.Situacao == SituacaoReserva.Ativa, "reserva nova: Ativa");
    res.Atender();
    Verificar(res.Situacao == SituacaoReserva.Atendida && !res.EstaAtiva, "Atender");
    var res2 = new Reserva(2, livro, ana, d1);
    res2.Cancelar();
    Verificar(res2.Situacao == SituacaoReserva.Cancelada && !res2.EstaAtiva, "Cancelar");

    var multa = new Multa(1, ana, emp2, 3);
    Verificar(multa.Valor == 6.00m && multa.Situacao == SituacaoMulta.Pendente, "multa nova: valor e Pendente");
    multa.MarcarComoPaga();
    Verificar(multa.Situacao == SituacaoMulta.Paga, "MarcarComoPaga");
}

// ===== 4. Membros na Biblioteca =====
Console.WriteLine("== 4. Membros ==");
{
    var b = new Biblioteca();
    var ana = new Aluno("Ana Souza", "1001");
    b.CadastrarMembro(ana);
    Verificar(b.BuscarMembro("1001") == ana, "cadastrar e buscar membro");
    Verificar(Lanca<RegistroDuplicadoException>(() => b.CadastrarMembro(new Professor("Outra", "1001"))), "matricula duplicada");
    Verificar(Lanca<MembroInvalidoException>(() => b.CadastrarMembro(new Aluno("", "9"))), "cadastro invalido (nome vazio)");
    Verificar(Lanca<MembroInvalidoException>(() => b.BuscarMembro("9999")), "BuscarMembro inexistente");
    Verificar(Lanca<MembroInvalidoException>(() => b.BuscarMembro("9")), "membro invalido nao foi cadastrado");
    b.AtualizarMembro(ana, "Ana Maria Souza");
    Verificar(ana.Nome == "Ana Maria Souza", "AtualizarMembro");
    Verificar(Lanca<EntradaInvalidaException>(() => b.AtualizarMembro(ana, "  ")), "AtualizarMembro com nome vazio");
    Verificar(ana.Nome == "Ana Maria Souza", "nome nao mudou apos recusa");
    b.RemoverMembro(ana);
    Verificar(Lanca<MembroInvalidoException>(() => b.BuscarMembro("1001")), "RemoverMembro");
}

// ===== 5. Acervo (livros e exemplares) =====
Console.WriteLine("== 5. Acervo ==");
{
    var b = new Biblioteca();
    var livro = new Livro("Algoritmos", "Cormen", "978-1");
    b.CadastrarLivro(livro);
    Verificar(b.BuscarLivros("978-1").Count == 1, "cadastrar livro");
    Verificar(Lanca<RegistroDuplicadoException>(() => b.CadastrarLivro(new Livro("Outro", "Fulano", "978-1"))), "ISBN duplicado");
    Verificar(Lanca<EntradaInvalidaException>(() => b.CadastrarLivro(new Livro("", "Fulano", "978-2"))), "titulo vazio");
    Verificar(Lanca<EntradaInvalidaException>(() => b.CadastrarLivro(new Livro("T", " ", "978-2"))), "autor em branco");
    Verificar(Lanca<EntradaInvalidaException>(() => b.CadastrarLivro(new Livro("T", "A", ""))), "ISBN vazio");

    var outro = new Livro("Redes", "Tanenbaum", "978-3");
    b.CadastrarLivro(outro);
    b.AtualizarLivro(livro, "Algoritmos 2", "Cormen et al", "978-1");
    Verificar(livro.Titulo == "Algoritmos 2" && livro.Isbn == "978-1", "AtualizarLivro mantendo o proprio ISBN");
    b.AtualizarLivro(livro, "Algoritmos 2", "Cormen et al", "978-9");
    Verificar(livro.Isbn == "978-9", "AtualizarLivro com ISBN novo");
    Verificar(Lanca<RegistroDuplicadoException>(() => b.AtualizarLivro(livro, "X", "Y", "978-3")), "AtualizarLivro com ISBN de outro livro");
    Verificar(livro.Isbn == "978-9", "ISBN nao mudou apos recusa");
    Verificar(Lanca<EntradaInvalidaException>(() => b.AtualizarLivro(livro, "", "Y", "978-8")), "AtualizarLivro com titulo vazio");
    Verificar(livro.Titulo == "Algoritmos 2", "titulo nao mudou apos recusa");

    Exemplar ex = b.CadastrarExemplar(livro, "PAT-1");
    Verificar(b.BuscarExemplar("PAT-1") == ex, "cadastrar e buscar exemplar");
    Verificar(Lanca<RegistroDuplicadoException>(() => b.CadastrarExemplar(livro, "PAT-1")), "patrimonio duplicado (mesmo livro)");
    Verificar(Lanca<RegistroDuplicadoException>(() => b.CadastrarExemplar(outro, "PAT-1")), "patrimonio duplicado (outro livro)");
    Verificar(Lanca<EntradaInvalidaException>(() => b.CadastrarExemplar(livro, "")), "patrimonio vazio");
    Verificar(Lanca<LivroNaoEncontradoException>(() => b.CadastrarExemplar(new Livro("Fantasma", "X", "000"), "PAT-2")), "exemplar de livro nao cadastrado");
    Verificar(Lanca<ExemplarNaoEncontradoException>(() => b.BuscarExemplar("ZZ")), "BuscarExemplar inexistente");

    Verificar(b.BuscarLivros("algoritmos").Count == 1, "busca por titulo ignora maiusculas");
    Verificar(b.BuscarLivros("TANEN").Count == 1, "busca por autor, parcial");
    Verificar(b.BuscarLivros("978-3").Count == 1, "busca por ISBN");
    Verificar(b.BuscarLivros("nada disso").Count == 0, "busca sem resultado devolve lista vazia");
    Verificar(Lanca<EntradaInvalidaException>(() => b.BuscarLivros("  ")), "busca com termo vazio");

    Verificar(Lanca<RemocaoNaoPermitidaException>(() => b.RemoverLivro(livro)), "RemoverLivro com exemplares");
    b.RemoverLivro(outro);
    Verificar(b.BuscarLivros("Redes").Count == 0, "RemoverLivro sem exemplares");

    ex.MarcarEmprestado();
    Verificar(Lanca<RemocaoNaoPermitidaException>(() => b.RemoverExemplar(ex)), "RemoverExemplar emprestado");
    ex.MarcarDisponivel();
    b.RemoverExemplar(ex);
    Verificar(Lanca<ExemplarNaoEncontradoException>(() => b.BuscarExemplar("PAT-1")), "RemoverExemplar disponivel");
    b.RemoverLivro(livro);
    Verificar(b.BuscarLivros("Algoritmos").Count == 0, "livro removido apos remover o exemplar");
}

// ===== 6. Registrar emprestimo =====
Console.WriteLine("== 6. Registrar emprestimo ==");
{
    var (b, dom, alg, redes) = Base();
    var ana = b.BuscarMembro("1001");
    var carlos = b.BuscarMembro("2001");

    Emprestimo e = b.RegistrarEmprestimo("1001", "PAT-001", d1);
    Verificar(e.Codigo == 1, "primeiro emprestimo tem codigo 1");
    Verificar(e.Membro == ana && e.Exemplar.CodigoPatrimonio == "PAT-001", "emprestimo ligado ao membro e ao exemplar");
    Verificar(e.DataPrevistaDevolucao == d1.AddDays(14), "prazo de 14 dias");
    Verificar(e.Exemplar.Disponibilidade == Disponibilidade.Emprestado, "exemplar fica Emprestado");
    Verificar(b.ContarEmprestimosAtivos(ana) == 1, "1 emprestimo ativo");
    Verificar(b.LocalizarEmprestimoAtivo(e.Exemplar) == e, "LocalizarEmprestimoAtivo");

    Verificar(Lanca<MembroInvalidoException>(() => b.RegistrarEmprestimo("9999", "PAT-003", d1)), "membro inexistente");
    Verificar(Lanca<ExemplarNaoEncontradoException>(() => b.RegistrarEmprestimo("1001", "ZZ", d1)), "exemplar inexistente");
    Verificar(Lanca<ExemplarIndisponivelException>(() => b.RegistrarEmprestimo("2001", "PAT-001", d1)), "exemplar ja emprestado");
    Verificar(b.ListarEmprestimos().Count == 1 && b.ContarEmprestimosAtivos(carlos) == 0, "recusa nao altera nada (tudo ou nada)");

    b.BuscarExemplar("PAT-004").AlterarEstado(EstadoConservacao.Danificado);
    Verificar(Lanca<ExemplarIndisponivelException>(() => b.RegistrarEmprestimo("2001", "PAT-004", d1)), "exemplar Danificado");
    b.BuscarExemplar("PAT-004").AlterarEstado(EstadoConservacao.Indisponivel);
    Verificar(Lanca<ExemplarIndisponivelException>(() => b.RegistrarEmprestimo("2001", "PAT-004", d1)), "exemplar Indisponivel");
    Verificar(b.BuscarExemplar("PAT-004").Disponibilidade == Disponibilidade.Disponivel, "exemplar recusado continua Disponivel");
    b.BuscarExemplar("PAT-004").AlterarEstado(EstadoConservacao.Bom);
    Emprestimo regularizado = b.RegistrarEmprestimo("2001", "PAT-004", d1);
    Verificar(regularizado.Codigo == 2, "recusas nao consumiram codigos; exemplar regularizado e emprestado");

    // limite de 3 emprestimos ativos (Ana ja tem PAT-001)
    b.RegistrarEmprestimo("1001", "PAT-003", d1);
    b.RegistrarEmprestimo("1001", "PAT-005", d1);
    Verificar(b.ContarEmprestimosAtivos(ana) == 3, "Ana com 3 emprestimos ativos");
    Verificar(Lanca<LimiteEmprestimosException>(() => b.RegistrarEmprestimo("1001", "PAT-002", d1)), "quarto emprestimo recusado");
    Verificar(b.ContarEmprestimosAtivos(ana) == 3 && b.BuscarExemplar("PAT-002").Disponibilidade == Disponibilidade.Disponivel, "limite: nada foi alterado");
    Emprestimo outro = b.RegistrarEmprestimo("3001", "PAT-002", d1);
    Verificar(outro.Codigo == 5, "outro membro nao e afetado pelo limite");
}

// ===== 7. Reserva atendida pelo emprestimo =====
Console.WriteLine("== 7. Reserva atendida pelo emprestimo ==");
{
    var (b, dom, alg, redes) = Base();
    b.RegistrarEmprestimo("1001", "PAT-001", d1);
    Reserva r = b.RealizarReserva("2001", dom, d1);
    Verificar(r.EstaAtiva, "reserva do Carlos Ativa");
    b.RegistrarEmprestimo("3001", "PAT-002", d1);
    Verificar(r.EstaAtiva, "emprestimo de outro membro nao atende a reserva");
    b.RegistrarDevolucao("PAT-001", d1.AddDays(1));
    b.RegistrarEmprestimo("2001", "PAT-001", d1.AddDays(2));
    Verificar(r.Situacao == SituacaoReserva.Atendida, "emprestimo ao dono da reserva marca Atendida");
    Verificar(b.BuscarReservaAtiva(b.BuscarMembro("2001"), dom) == null, "nao ha mais reserva ativa");
}

// ===== 8. Registrar devolucao e multa =====
Console.WriteLine("== 8. Devolucao e multa ==");
{
    var (b, dom, alg, redes) = Base();
    var ana = b.BuscarMembro("1001");

    b.RegistrarEmprestimo("1001", "PAT-001", d1);
    Multa? m0 = b.RegistrarDevolucao("PAT-001", d1.AddDays(14));
    Verificar(m0 == null, "devolucao no ultimo dia: sem multa");
    Verificar(b.BuscarExemplar("PAT-001").Disponibilidade == Disponibilidade.Disponivel, "exemplar volta a Disponivel");
    Verificar(b.ContarEmprestimosAtivos(ana) == 0 && b.ListarMultas().Count == 0, "emprestimo encerrado, sem multas");
    Verificar(Lanca<SemEmprestimoAtivoException>(() => b.RegistrarDevolucao("PAT-001", d1.AddDays(15))), "devolver exemplar sem emprestimo ativo");
    Verificar(Lanca<ExemplarNaoEncontradoException>(() => b.RegistrarDevolucao("ZZ", d1)), "devolver exemplar inexistente");

    b.RegistrarEmprestimo("1001", "PAT-001", d1);
    Multa? m1 = b.RegistrarDevolucao("PAT-001", d1.AddDays(20));
    Verificar(m1 != null && m1.Valor == 12.00m && m1.Situacao == SituacaoMulta.Pendente, "6 dias de atraso: multa de 12,00 Pendente");
    Verificar(m1 != null && m1.Codigo == 1 && m1.Membro == ana && !m1.Emprestimo.EstaAtivo, "multa ligada ao membro e ao emprestimo");

    // data de devolucao antes da retirada: recusa e nada muda
    b.RegistrarEmprestimo("1001", "PAT-001", d1.AddDays(9));
    Verificar(Lanca<EntradaInvalidaException>(() => b.RegistrarDevolucao("PAT-001", d1.AddDays(8))), "devolucao antes da retirada");
    Verificar(b.BuscarExemplar("PAT-001").Disponibilidade == Disponibilidade.Emprestado && b.ContarEmprestimosAtivos(ana) == 1, "recusa mantem emprestimo ativo (tudo ou nada)");
    Multa? m2 = b.RegistrarDevolucao("PAT-001", d1.AddDays(9 + 14 + 8));
    Verificar(m2 != null && m2.Valor == 16.00m && m2.Codigo == 2, "8 dias de atraso: 16,00; codigo 2 (a recusa nao consumiu codigo)");

    // teto
    b.RegistrarEmprestimo("1001", "PAT-002", d1);
    Multa? m3 = b.RegistrarDevolucao("PAT-002", d1.AddDays(14 + 100));
    Verificar(m3 != null && m3.Valor == 50.00m && m3.Codigo == 3, "100 dias de atraso: multa limitada ao teto");
    Verificar(b.ListarMultas().Count == 3, "tres multas registradas");
}

// ===== 9. Reservas =====
Console.WriteLine("== 9. Reservas ==");
{
    var (b, dom, alg, redes) = Base();
    var ana = b.BuscarMembro("1001");
    var carlos = b.BuscarMembro("2001");

    Verificar(Lanca<ReservaNaoPermitidaException>(() => b.RealizarReserva("1001", dom, d1)), "todos os exemplares disponiveis");
    b.RegistrarEmprestimo("2001", "PAT-001", d1);
    Reserva r1 = b.RealizarReserva("1001", dom, d1.AddDays(1));
    Verificar(r1.Codigo == 1 && r1.EstaAtiva && r1.Livro == dom && r1.Membro == ana, "reserva criada: Ativa, ligada ao livro e ao membro");
    Verificar(Lanca<ReservaNaoPermitidaException>(() => b.RealizarReserva("1001", dom, d1.AddDays(2))), "reserva duplicada");
    Verificar(Lanca<ReservaNaoPermitidaException>(() => b.RealizarReserva("2001", dom, d1.AddDays(2))), "membro ja tem o livro emprestado");
    Verificar(Lanca<LivroNaoEncontradoException>(() => b.RealizarReserva("1001", new Livro("Fantasma", "X", "000"), d1)), "livro nao cadastrado");
    Verificar(Lanca<MembroInvalidoException>(() => b.RealizarReserva("9999", dom, d1)), "membro inexistente");
    Verificar(b.ListarReservas().Count == 1, "recusas nao criaram reservas");

    Reserva r2 = b.RealizarReserva("3001", dom, d1);
    Verificar(r2.Codigo == 2, "recusas nao consumiram codigos");
    Reserva? maisAntiga = b.ReservaAtivaMaisAntiga(dom);
    Verificar(maisAntiga != null && maisAntiga.Codigo == 2, "reserva mais antiga (por data)");
    Verificar(b.BuscarReservaAtiva(ana, dom) == r1, "BuscarReservaAtiva");
    Verificar(b.BuscarReservaAtiva(ana, alg) == null, "BuscarReservaAtiva de outro livro: nulo");
    Verificar(b.ReservaAtivaMaisAntiga(alg) == null, "livro sem reservas: nulo");

    b.CancelarReserva(2);
    Verificar(r2.Situacao == SituacaoReserva.Cancelada, "CancelarReserva");
    Reserva? agora = b.ReservaAtivaMaisAntiga(dom);
    Verificar(agora != null && agora.Codigo == 1, "mais antiga ignora cancelada");
    Verificar(Lanca<EntradaInvalidaException>(() => b.CancelarReserva(2)), "cancelar reserva ja cancelada");
    Verificar(Lanca<EntradaInvalidaException>(() => b.CancelarReserva(99)), "cancelar reserva inexistente");
    b.CancelarReserva(1);
    Verificar(b.ReservaAtivaMaisAntiga(dom) == null, "sem reservas ativas: nulo");
    Verificar(r1.Situacao == SituacaoReserva.Cancelada, "reserva 1 cancelada");
}

// ===== 10. Pagamento de multa =====
Console.WriteLine("== 10. Pagamento de multa ==");
{
    var (b, dom, alg, redes) = Base();
    b.RegistrarEmprestimo("1001", "PAT-001", d1);
    Multa? m = b.RegistrarDevolucao("PAT-001", d1.AddDays(20));
    Verificar(m != null && b.BuscarMulta(1) == m, "BuscarMulta");
    Verificar(Lanca<EntradaInvalidaException>(() => b.BuscarMulta(99)), "BuscarMulta inexistente");
    b.RegistrarPagamentoMulta(1);
    Verificar(m != null && m.Situacao == SituacaoMulta.Paga, "pagamento registrado");
    Verificar(Lanca<EntradaInvalidaException>(() => b.RegistrarPagamentoMulta(1)), "pagar multa ja paga");
    Verificar(Lanca<EntradaInvalidaException>(() => b.RegistrarPagamentoMulta(99)), "pagar multa inexistente");
}

// ===== 11. Remocao de membro com vinculos =====
Console.WriteLine("== 11. Remocao de membro com vinculos ==");
{
    var (b, dom, alg, redes) = Base();
    var ana = b.BuscarMembro("1001");
    var marta = b.BuscarMembro("3001");

    b.RegistrarEmprestimo("1001", "PAT-001", d1);
    Verificar(Lanca<RemocaoNaoPermitidaException>(() => b.RemoverMembro(ana)), "membro com emprestimo ativo");
    b.RegistrarDevolucao("PAT-001", d1.AddDays(20));
    Verificar(Lanca<RemocaoNaoPermitidaException>(() => b.RemoverMembro(ana)), "membro com multa pendente");
    b.RegistrarPagamentoMulta(1);
    b.RemoverMembro(ana);
    Verificar(Lanca<MembroInvalidoException>(() => b.BuscarMembro("1001")), "membro removido apos quitar tudo");

    b.RegistrarEmprestimo("2001", "PAT-003", d1);
    b.RealizarReserva("3001", alg, d1);
    Verificar(Lanca<RemocaoNaoPermitidaException>(() => b.RemoverMembro(marta)), "membro com reserva ativa");
    b.CancelarReserva(1);
    b.RemoverMembro(marta);
    Verificar(Lanca<MembroInvalidoException>(() => b.BuscarMembro("3001")), "membro removido apos cancelar a reserva");
}

// ===== 12. Listar* devolvem copias =====
Console.WriteLine("== 12. Listar devolve copias ==");
{
    var (b, dom, alg, redes) = Base();
    b.RegistrarEmprestimo("1001", "PAT-001", d1);
    b.RegistrarDevolucao("PAT-001", d1.AddDays(20));
    b.RegistrarEmprestimo("2001", "PAT-003", d1);
    b.RealizarReserva("1001", alg, d1);

    var emprestimos = b.ListarEmprestimos();
    var reservas = b.ListarReservas();
    var multas = b.ListarMultas();
    emprestimos.Clear();
    reservas.Clear();
    multas.Clear();
    Verificar(b.ListarEmprestimos().Count == 2, "limpar a copia de emprestimos nao afeta a Biblioteca");
    Verificar(b.ListarReservas().Count == 1, "limpar a copia de reservas nao afeta a Biblioteca");
    Verificar(b.ListarMultas().Count == 1, "limpar a copia de multas nao afeta a Biblioteca");
}

Console.WriteLine();
Console.WriteLine($"RESULTADO: {ok} OK, {falhas} falha(s)");