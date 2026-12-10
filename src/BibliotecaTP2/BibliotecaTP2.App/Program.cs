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

Console.WriteLine($"RESULTADO 19a+19b+19c: {ok} OK, {falha} falha(s)");