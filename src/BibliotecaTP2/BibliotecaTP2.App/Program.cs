using BibliotecaTP2.Dominio;
using BibliotecaTP2.Dominio.Enumeracoes;
using BibliotecaTP2.Dominio.Excecoes;

int ok = 0, falha = 0;
void Checar(bool condicao, string nome)
{
    if (condicao) ok++;
    else { falha++; Console.WriteLine("FALHA: " + nome); }
}
bool Lanca<T>(Action acao) where T : Exception
{
    try { acao(); return false; }
    catch (T) { return true; }
    catch (Exception) { return false; }
}
bool NaoLanca(Action acao)
{
    try { acao(); return true; }
    catch (Exception) { return false; }
}

// ===== 19a =====
var b = new Biblioteca();
Checar(b.ListarEmprestimos().Count == 0, "emprestimos vazio");
Checar(b.ListarReservas().Count == 0, "reservas vazio");
Checar(b.ListarMultas().Count == 0, "multas vazio");
var copia = b.ListarEmprestimos();
copia.Add(null!);
Checar(b.ListarEmprestimos().Count == 0, "copia nao afeta interna");

// ===== 19b =====
var ana = new Aluno("Ana", "100");
var bruno = new Professor("Bruno", "200");
var carla = new Funcionario("Carla", "300");
b.CadastrarMembro(ana);
Checar(ReferenceEquals(b.BuscarMembro("100"), ana), "ana cadastrada e encontrada");
b.CadastrarMembro(bruno);
b.CadastrarMembro(carla);
Checar(ReferenceEquals(b.BuscarMembro("200"), bruno), "bruno encontrado");
Checar(ReferenceEquals(b.BuscarMembro("300"), carla), "carla encontrada");
Checar(Lanca<RegistroDuplicadoException>(() => b.CadastrarMembro(new Aluno("Outra", "100"))), "duplicada aluno");
Checar(Lanca<RegistroDuplicadoException>(() => b.CadastrarMembro(new Professor("Outro", "200"))), "duplicada professor");
Checar(b.BuscarMembro("100").Nome == "Ana", "duplicada nao substituiu a original");
Checar(Lanca<MembroInvalidoException>(() => b.CadastrarMembro(new Aluno("", "400"))), "nome vazio recusado");
Checar(Lanca<MembroInvalidoException>(() => b.CadastrarMembro(new Aluno("Dani", "  "))), "matricula vazia recusada");
Checar(Lanca<MembroInvalidoException>(() => b.BuscarMembro("400")), "invalido nao foi registrado");
Checar(Lanca<MembroInvalidoException>(() => b.BuscarMembro("999")), "busca inexistente");
b.AtualizarMembro(ana, "Ana Souza");
Checar(ana.Nome == "Ana Souza", "nome atualizado");
Checar(Lanca<EntradaInvalidaException>(() => b.AtualizarMembro(ana, "")), "nome vazio recusado (atualizar)");
Checar(Lanca<EntradaInvalidaException>(() => b.AtualizarMembro(ana, "   ")), "nome so espacos recusado");
Checar(ana.Nome == "Ana Souza", "nome nao mudou apos recusa");
b.RemoverMembro(carla);
Checar(Lanca<MembroInvalidoException>(() => b.BuscarMembro("300")), "carla removida");
Checar(ReferenceEquals(b.BuscarMembro("100"), ana), "outros membros continuam");
b.CadastrarMembro(new Funcionario("Carla Nova", "300"));
Checar(b.BuscarMembro("300").Nome == "Carla Nova", "matricula reutilizada apos remocao");

// ===== 19c: livros =====
var l1 = new Livro("Dom Casmurro", "Machado de Assis", "111");
var l2 = new Livro("O Cortico", "Aluisio Azevedo", "222");
b.CadastrarLivro(l1);
b.CadastrarLivro(l2);
Checar(b.BuscarLivros("casmurro").Count == 1, "l1 cadastrado");
Checar(b.BuscarLivros("cortico").Count == 1, "l2 cadastrado (segundo livro)");
Checar(Lanca<RegistroDuplicadoException>(() => b.CadastrarLivro(new Livro("Outro", "X", "111"))), "isbn duplicado");
Checar(Lanca<EntradaInvalidaException>(() => b.CadastrarLivro(new Livro("", "A", "333"))), "titulo vazio");
Checar(Lanca<EntradaInvalidaException>(() => b.CadastrarLivro(new Livro("T", "  ", "333"))), "autor so espacos");
Checar(Lanca<EntradaInvalidaException>(() => b.CadastrarLivro(new Livro("T", "A", ""))), "isbn vazio");
Checar(b.BuscarLivros("333").Count == 0, "invalidos nao foram registrados");

// ===== 19c: busca =====
Checar(b.BuscarLivros("MACHADO").Count == 1, "busca por autor sem diferenciar maiuscula");
Checar(b.BuscarLivros("dom").Count == 1, "busca parcial no titulo");
Checar(ReferenceEquals(b.BuscarLivros("222")[0], l2), "busca por isbn");
Checar(b.BuscarLivros("inexistente").Count == 0, "busca sem resultado devolve lista vazia");
Checar(Lanca<EntradaInvalidaException>(() => b.BuscarLivros("")), "termo vazio");
Checar(Lanca<EntradaInvalidaException>(() => b.BuscarLivros("  ")), "termo so espacos");

// ===== 19c: atualizar livro =====
Checar(NaoLanca(() => b.AtualizarLivro(l1, "Dom Casmurro (ed.)", "Machado de Assis", "111")), "atualizar mantendo o proprio isbn");
Checar(l1.Titulo == "Dom Casmurro (ed.)", "titulo atualizado");
Checar(NaoLanca(() => b.AtualizarLivro(l1, "Dom Casmurro (ed.)", "Machado de Assis", "444")), "atualizar para isbn novo");
Checar(l1.Isbn == "444", "isbn atualizado");
Checar(Lanca<RegistroDuplicadoException>(() => b.AtualizarLivro(l1, "X", "Y", "222")), "isbn de outro livro recusado");
Checar(l1.Isbn == "444", "isbn nao mudou apos recusa");
Checar(Lanca<EntradaInvalidaException>(() => b.AtualizarLivro(l1, "", "Y", "555")), "titulo novo vazio recusado");
Checar(l1.Titulo == "Dom Casmurro (ed.)", "titulo nao mudou apos recusa");
Checar(NaoLanca(() => b.CadastrarLivro(new Livro("Novo", "Fulano", "111"))), "isbn antigo ficou livre");
Checar(b.BuscarLivros("Fulano").Count == 1, "livro com isbn reaproveitado cadastrado");

// ===== 19c: exemplares =====
var e1 = b.CadastrarExemplar(l1, "P-1");
Checar(ReferenceEquals(b.BuscarExemplar("P-1"), e1), "e1 encontrado");
Checar(ReferenceEquals(e1.Livro, l1), "e1 pertence a l1");
Checar(e1.Disponibilidade == Disponibilidade.Disponivel, "e1 comeca disponivel");
var e2 = b.CadastrarExemplar(l2, "P-2");
Checar(ReferenceEquals(b.BuscarExemplar("P-2"), e2), "e2 encontrado (segundo livro)");
Checar(Lanca<RegistroDuplicadoException>(() => b.CadastrarExemplar(l2, "P-1")), "codigo duplicado em outro livro");
Checar(Lanca<EntradaInvalidaException>(() => b.CadastrarExemplar(l1, " ")), "codigo vazio");
var fora = new Livro("Fora", "Z", "999");
Checar(Lanca<LivroNaoEncontradoException>(() => b.CadastrarExemplar(fora, "P-9")), "livro nao cadastrado");
Checar(!fora.PossuiExemplares(), "livro fora nao recebeu exemplar");
Checar(Lanca<ExemplarNaoEncontradoException>(() => b.BuscarExemplar("NAO")), "exemplar inexistente");
Checar(l1.Exemplares.Count == 1, "l1 tem 1 exemplar");

// ===== 19c: remocoes =====
Checar(Lanca<RemocaoNaoPermitidaException>(() => b.RemoverLivro(l1)), "livro com exemplares nao remove");
Checar(b.BuscarLivros("444").Count == 1, "l1 continua cadastrado");
Checar(NaoLanca(() => b.RemoverExemplar(e1)), "remover exemplar disponivel");
Checar(Lanca<ExemplarNaoEncontradoException>(() => b.BuscarExemplar("P-1")), "e1 removido");
Checar(l1.Exemplares.Count == 0, "l1 sem exemplares");
Checar(NaoLanca(() => b.RemoverLivro(l1)), "remover livro sem exemplares");
Checar(b.BuscarLivros("444").Count == 0, "l1 removido");
var e3 = b.CadastrarExemplar(l2, "P-1");
Checar(ReferenceEquals(b.BuscarExemplar("P-1"), e3), "codigo reutilizado apos remocao");
e2.MarcarEmprestado();
Checar(Lanca<RemocaoNaoPermitidaException>(() => b.RemoverExemplar(e2)), "exemplar emprestado nao remove");
Checar(ReferenceEquals(b.BuscarExemplar("P-2"), e2), "e2 continua cadastrado");

// ===== 19d: biblioteca nova =====
var c = new Biblioteca();
var m1 = new Aluno("Maria", "1");
var m2 = new Professor("Paulo", "2");
c.CadastrarMembro(m1);
c.CadastrarMembro(m2);
var lv = new Livro("Algoritmos", "Cormen", "A1");
var lv2 = new Livro("Redes", "Tanenbaum", "B2");
c.CadastrarLivro(lv);
c.CadastrarLivro(lv2);
var x1 = c.CadastrarExemplar(lv, "X1");
var x2 = c.CadastrarExemplar(lv, "X2");
var x3 = c.CadastrarExemplar(lv, "X3");
var x4 = c.CadastrarExemplar(lv, "X4");
var y1 = c.CadastrarExemplar(lv2, "Y1");
DateTime d0 = new DateTime(2026, 3, 1);

Checar(c.ContarEmprestimosAtivos(m1) == 0, "m1 comeca sem emprestimos");
var emp1 = c.RegistrarEmprestimo("1", "X1", d0);
Checar(ReferenceEquals(emp1.Membro, m1), "emp1 membro");
Checar(ReferenceEquals(emp1.Exemplar, x1), "emp1 exemplar");
Checar(emp1.EstaAtivo, "emp1 ativo");
Checar(x1.Disponibilidade == Disponibilidade.Emprestado, "x1 emprestado");
Checar(emp1.DataPrevistaDevolucao == d0.AddDays(14), "prazo de 14 dias");
Checar(emp1.Codigo == 1, "emp1 codigo 1");
Checar(c.ContarEmprestimosAtivos(m1) == 1, "m1 com 1 emprestimo");
Checar(c.ListarEmprestimos().Count == 1, "lista com 1 emprestimo");
var emp2 = c.RegistrarEmprestimo("1", "X2", d0);
Checar(emp2.Codigo == 2, "emp2 codigo 2");
Checar(ReferenceEquals(c.LocalizarEmprestimoAtivo(x1), emp1), "localizar emprestimo ativo de x1");
Checar(Lanca<SemEmprestimoAtivoException>(() => c.LocalizarEmprestimoAtivo(x3)), "x3 sem emprestimo ativo");

Checar(Lanca<ExemplarIndisponivelException>(() => c.RegistrarEmprestimo("2", "X1", d0)), "exemplar ja emprestado");
Checar(Lanca<MembroInvalidoException>(() => c.RegistrarEmprestimo("99", "X3", d0)), "matricula inexistente");
Checar(Lanca<ExemplarNaoEncontradoException>(() => c.RegistrarEmprestimo("2", "ZZ", d0)), "exemplar inexistente");
x3.AlterarEstado(EstadoConservacao.Danificado);
Checar(Lanca<ExemplarIndisponivelException>(() => c.RegistrarEmprestimo("2", "X3", d0)), "exemplar danificado");
Checar(x3.Disponibilidade == Disponibilidade.Disponivel, "recusa nao alterou x3");

var emp3 = c.RegistrarEmprestimo("1", "X4", d0);
Checar(emp3.Codigo == 3, "recusas nao consumiram codigo");
Checar(c.ContarEmprestimosAtivos(m1) == 3, "m1 com 3 emprestimos");
Checar(Lanca<LimiteEmprestimosException>(() => c.RegistrarEmprestimo("1", "Y1", d0)), "quarto emprestimo recusado");
Checar(y1.Disponibilidade == Disponibilidade.Disponivel, "recusa por limite nao alterou y1");
x3.AlterarEstado(EstadoConservacao.Bom);
var emp4 = c.RegistrarEmprestimo("2", "X3", d0);
Checar(emp4.Codigo == 4, "emp4 codigo 4");
Checar(Lanca<RemocaoNaoPermitidaException>(() => c.RemoverMembro(m1)), "membro com emprestimo ativo nao remove");
Checar(Lanca<RemocaoNaoPermitidaException>(() => c.RemoverExemplar(x1)), "exemplar emprestado nao remove");

Checar(Lanca<ExemplarNaoEncontradoException>(() => c.RegistrarDevolucao("ZZ", d0)), "devolucao de exemplar inexistente");
Checar(Lanca<SemEmprestimoAtivoException>(() => c.RegistrarDevolucao("Y1", d0)), "devolucao sem emprestimo ativo");
Checar(Lanca<EntradaInvalidaException>(() => c.RegistrarDevolucao("X1", d0.AddDays(-1))), "devolucao antes da retirada");
Checar(emp1.EstaAtivo, "recusa nao encerrou emp1");
Checar(x1.Disponibilidade == Disponibilidade.Emprestado, "recusa nao liberou x1");

var r1 = c.RegistrarDevolucao("X1", d0.AddDays(14));
Checar(r1 == null, "ultimo dia do prazo sem multa");
Checar(!emp1.EstaAtivo, "emp1 encerrado");
Checar(x1.Disponibilidade == Disponibilidade.Disponivel, "x1 disponivel");
Checar(c.ContarEmprestimosAtivos(m1) == 2, "m1 com 2 emprestimos");
Checar(c.ListarMultas().Count == 0, "nenhuma multa ainda");

var r2 = c.RegistrarDevolucao("X2", d0.AddDays(15));
Checar(r2 != null && r2.Valor == 2.00m, "1 dia de atraso = R$ 2,00");
Checar(r2 != null && r2.Situacao == SituacaoMulta.Pendente, "multa pendente");
Checar(r2 != null && ReferenceEquals(r2.Membro, m1), "multa do membro");
Checar(r2 != null && ReferenceEquals(r2.Emprestimo, emp2), "multa do emprestimo");
Checar(c.ListarMultas().Count == 1, "1 multa registrada");
Checar(r2 != null && r2.Codigo == 1, "multa codigo 1");

var r3 = c.RegistrarDevolucao("X4", d0.AddDays(114));
Checar(r3 != null && r3.Valor == 50.00m, "100 dias de atraso = teto R$ 50,00");
Checar(r3 != null && r3.Codigo == 2, "multa codigo 2");
Checar(Lanca<SemEmprestimoAtivoException>(() => c.RegistrarDevolucao("X1", d0.AddDays(20))), "devolver duas vezes");
Checar(Lanca<RemocaoNaoPermitidaException>(() => c.RemoverMembro(m1)), "membro com multa pendente nao remove");
Checar(c.ContarEmprestimosAtivos(m1) == 0, "m1 sem emprestimos ativos");
Checar(NaoLanca(() => c.RemoverExemplar(x1)), "exemplar devolvido pode ser removido");
Checar(Lanca<ExemplarNaoEncontradoException>(() => c.BuscarExemplar("X1")), "x1 removido");

Checar(c.BuscarReservaAtiva(m1, lv) == null, "sem reserva ativa");
Checar(c.ReservaAtivaMaisAntiga(lv) == null, "sem reserva mais antiga");

x3.AlterarEstado(EstadoConservacao.Danificado);
var r4 = c.RegistrarDevolucao("X3", d0.AddDays(3));
Checar(r4 == null, "devolucao antecipada sem multa");
Checar(x3.Disponibilidade == Disponibilidade.Disponivel, "x3 disponivel apos devolucao");
Checar(x3.EstadoConservacao == EstadoConservacao.Danificado, "devolucao nao muda o estado");
Checar(Lanca<ExemplarIndisponivelException>(() => c.RegistrarEmprestimo("2", "X3", d0.AddDays(4))), "danificado nao e emprestado de novo");

// ===== 19e: biblioteca nova =====
var d = new Biblioteca();
var u1 = new Aluno("Lia", "1");
var u2 = new Professor("Leo", "2");
var u3 = new Funcionario("Lu", "3");
d.CadastrarMembro(u1);
d.CadastrarMembro(u2);
d.CadastrarMembro(u3);
var lvA = new Livro("Java", "Autor A", "J1");
var lvB = new Livro("Python", "Autor B", "P1");
var lvC = new Livro("Vazio", "Autor C", "V1");
d.CadastrarLivro(lvA);
d.CadastrarLivro(lvB);
d.CadastrarLivro(lvC);
d.CadastrarExemplar(lvA, "J-1");
d.CadastrarExemplar(lvA, "J-2");
d.CadastrarExemplar(lvB, "P-1");
DateTime t0 = new DateTime(2026, 5, 1);

// recusas antes de qualquer emprestimo
Checar(Lanca<ReservaNaoPermitidaException>(() => d.RealizarReserva("1", lvA, t0)), "todos disponiveis: reserva recusada");
Checar(d.ListarReservas().Count == 0, "recusa nao registrou reserva");
Checar(Lanca<ReservaNaoPermitidaException>(() => d.RealizarReserva("1", lvC, t0)), "livro sem exemplares: reserva recusada");
var fora2 = new Livro("Fora", "Z", "F1");
Checar(Lanca<LivroNaoEncontradoException>(() => d.RealizarReserva("1", fora2, t0)), "livro nao cadastrado");
Checar(Lanca<MembroInvalidoException>(() => d.RealizarReserva("99", lvA, t0)), "matricula inexistente");

d.RegistrarEmprestimo("3", "J-1", t0);
Checar(Lanca<ReservaNaoPermitidaException>(() => d.RealizarReserva("3", lvA, t0)), "membro ja tem o livro emprestado");

// reserva feliz
var rs1 = d.RealizarReserva("1", lvA, t0.AddDays(1));
Checar(rs1.EstaAtiva, "rs1 ativa");
Checar(ReferenceEquals(rs1.Livro, lvA), "rs1 livro");
Checar(ReferenceEquals(rs1.Membro, u1), "rs1 membro");
Checar(rs1.Codigo == 1, "rs1 codigo 1");
Checar(rs1.DataReserva == t0.AddDays(1), "rs1 data");
Checar(d.ListarReservas().Count == 1, "rs1 guardada na lista");
Checar(ReferenceEquals(d.BuscarReservaAtiva(u1, lvA), rs1), "buscar reserva ativa");
Checar(Lanca<ReservaNaoPermitidaException>(() => d.RealizarReserva("1", lvA, t0.AddDays(2))), "reserva duplicada recusada");
Checar(d.ListarReservas().Count == 1, "duplicada nao foi registrada");

// segunda reserva, data anterior
var rs2 = d.RealizarReserva("2", lvA, t0);
Checar(rs2.Codigo == 2, "recusas nao consumiram codigo de reserva");
Checar(ReferenceEquals(d.ReservaAtivaMaisAntiga(lvA), rs2), "mais antiga e a de menor data");
Checar(d.BuscarReservaAtiva(u2, lvB) == null, "sem reserva em outro livro");
Checar(Lanca<RemocaoNaoPermitidaException>(() => d.RemoverMembro(u1)), "membro com reserva ativa nao remove");

// cancelar
Checar(NaoLanca(() => d.CancelarReserva(2)), "cancelar reserva ativa");
Checar(!rs2.EstaAtiva, "rs2 nao ativa");
Checar(rs2.Situacao == SituacaoReserva.Cancelada, "rs2 cancelada");
Checar(ReferenceEquals(d.ReservaAtivaMaisAntiga(lvA), rs1), "mais antiga passa a ser rs1");
Checar(Lanca<EntradaInvalidaException>(() => d.CancelarReserva(2)), "cancelar de novo recusado");
Checar(Lanca<EntradaInvalidaException>(() => d.CancelarReserva(99)), "codigo inexistente");
Checar(rs1.EstaAtiva, "rs1 continua ativa");
var rs3 = d.RealizarReserva("2", lvA, t0.AddDays(3));
Checar(rs3.Codigo == 3, "rs3 codigo 3");

// emprestimo atende a reserva (UC07 A5)
d.RegistrarEmprestimo("1", "J-2", t0.AddDays(5));
Checar(rs1.Situacao == SituacaoReserva.Atendida, "rs1 atendida pelo emprestimo");
Checar(rs3.EstaAtiva, "rs3 de outro membro continua ativa");
Checar(ReferenceEquals(d.ReservaAtivaMaisAntiga(lvA), rs3), "mais antiga passa a ser rs3");
Checar(Lanca<ReservaNaoPermitidaException>(() => d.RealizarReserva("1", lvA, t0.AddDays(6))), "u1 agora tem o livro emprestado");

// devolucao nao altera reserva
Checar(d.RegistrarDevolucao("J-1", t0.AddDays(7)) == null, "devolucao sem multa");
Checar(rs3.EstaAtiva, "devolucao nao alterou rs3");
Checar(Lanca<EntradaInvalidaException>(() => d.CancelarReserva(1)), "cancelar reserva atendida recusado");
Checar(rs1.Situacao == SituacaoReserva.Atendida, "rs1 continua atendida");
d.CancelarReserva(3);
Checar(NaoLanca(() => d.RemoverMembro(u2)), "membro sem vinculos pode ser removido");

Console.WriteLine($"RESULTADO 19a a 19e: {ok} OK, {falha} falha(s)");

// ... [resto igual] ...

// ===== 19f: multas (reaproveita a Biblioteca c, com 2 multas pendentes) =====
Checar(ReferenceEquals(c.BuscarMulta(1), r2), "buscar multa 1");
Checar(ReferenceEquals(c.BuscarMulta(2), r3), "buscar multa 2");
Checar(Lanca<EntradaInvalidaException>(() => c.BuscarMulta(99)), "multa inexistente");
Checar(Lanca<EntradaInvalidaException>(() => c.RegistrarPagamentoMulta(99)), "pagar multa inexistente");
c.RegistrarPagamentoMulta(1);
Checar(r2 != null && r2.Situacao == SituacaoMulta.Paga, "multa 1 paga");
Checar(r3 != null && r3.Situacao == SituacaoMulta.Pendente, "multa 2 continua pendente");
Checar(Lanca<EntradaInvalidaException>(() => c.RegistrarPagamentoMulta(1)), "pagar de novo recusado");
Checar(Lanca<RemocaoNaoPermitidaException>(() => c.RemoverMembro(m1)), "multa 2 ainda pendente: membro nao remove");
c.RegistrarPagamentoMulta(2);
Checar(NaoLanca(() => c.RemoverMembro(m1)), "sem vinculos: membro removido");
Checar(Lanca<MembroInvalidoException>(() => c.BuscarMembro("1")), "m1 removido");
Checar(c.ListarMultas().Count == 2, "multas pagas continuam no historico");

Console.WriteLine($"RESULTADO 19a a 19f: {ok} OK, {falha} falha(s)");