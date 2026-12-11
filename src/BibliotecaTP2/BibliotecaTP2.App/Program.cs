using BibliotecaTP2.App;
using BibliotecaTP2.Dominio;

Console.OutputEncoding = System.Text.Encoding.UTF8;
Console.InputEncoding = System.Text.Encoding.UTF8;

var biblioteca = new Biblioteca();

// ===== Dados de exemplo (para a demonstração) =====

// Membros
biblioteca.CadastrarMembro(new Aluno("Ana Souza", "1001"));
biblioteca.CadastrarMembro(new Professor("Carlos Lima", "2001"));
biblioteca.CadastrarMembro(new Funcionario("Marta Dias", "3001"));

// Acervo
var domCasmurro = new Livro("Dom Casmurro", "Machado de Assis", "978-0000000001");
biblioteca.CadastrarLivro(domCasmurro);
biblioteca.CadastrarExemplar(domCasmurro, "PAT-001");
biblioteca.CadastrarExemplar(domCasmurro, "PAT-002");

var algoritmos = new Livro("Algoritmos", "Cormen", "978-0000000002");
biblioteca.CadastrarLivro(algoritmos);
biblioteca.CadastrarExemplar(algoritmos, "PAT-003");
biblioteca.CadastrarExemplar(algoritmos, "PAT-004");

var redes = new Livro("Redes de Computadores", "Tanenbaum", "978-0000000003");
biblioteca.CadastrarLivro(redes);
biblioteca.CadastrarExemplar(redes, "PAT-005");

// Empréstimos já existentes
// A: Ana está com Dom Casmurro há 20 dias (prazo vencido há 6 dias: devolver hoje gera multa de R$ 12,00)
biblioteca.RegistrarEmprestimo("1001", "PAT-002", DateTime.Today.AddDays(-20));
// B: Carlos está com Algoritmos há 3 dias (o livro passa a ter exemplar emprestado, então pode ser reservado)
biblioteca.RegistrarEmprestimo("2001", "PAT-003", DateTime.Today.AddDays(-3));

// ===== Início do programa =====
new Menu(biblioteca).Executar();