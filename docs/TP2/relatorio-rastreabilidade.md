# Relatório de Rastreabilidade (TP2)

**Instituto Infnet**
**Desenvolvimento Back-End**: Projeto de Bloco: Desenvolvimento Back-End
**Turma:** 2026T4
**Aluno:** Nickolas Alexandre de Oliveira Ferraz
**Entrega:** TP2 (modelagem orientada a objetos e implementação em C#), 11/12/2026

---

## 1. Objetivo e regra de ouro

Este relatório liga o modelo (diagrama de classes, diagramas de sequência e de comunicação) ao código C# do Sistema de Gestão de Biblioteca Universitária. Segui uma regra: o código deriva do modelo. Quando os dois divergiram, a intenção era mudar o diagrama primeiro e registrar a mudança. Na seção 6 estão todas as divergências que encontrei, inclusive as que ainda não foram refletidas nos diagramas.

Os diagramas estão em `docs/TP2/diagramas/` (PlantUML, com os `.puml` e os `.png`) e o código em `src/BibliotecaTP2/`.

## 2. Estrutura do código

A solução contém dois projetos:

- **BibliotecaTP2.Dominio** (biblioteca de classes): entidades, enumerações, exceções e a fachada `Biblioteca`. Nunca imprime nada nem lê entrada.
- **BibliotecaTP2.App** (console): `Program.cs` (dados de exemplo) e `Menu.cs`, que cuida da entrada e da saída.

Decisão: o `Menu` é uma classe de fronteira e não aparece no diagrama de classes, só nos de sequência e comunicação. A classe `Biblioteca` é uma fachada: guarda as coleções e aplica as regras na ordem dos casos de uso. As regras que dependem de um só objeto ficam nele (por exemplo, `Emprestimo.CalcularDiasAtraso` e `Exemplar.PodeSerEmprestado`).

## 3. Casos de uso: do modelo ao código

| UC | Classes e métodos principais | Diagramas | Menu |
|---|---|---|---|
| UC01 Consultar acervo | `Biblioteca.BuscarLivros`; `Livro` | Classes | Sim |
| UC02 Verificar disponibilidade | `BuscarLivros`; `Livro.ContarExemplaresDisponiveis` | Classes | Sim |
| UC03 Realizar reserva | `Biblioteca.RealizarReserva`, `BuscarReservaAtiva`, `MembroTemExemplarEmprestado`; `Livro.PossuiExemplarEmprestado`; `Reserva` | Sequência e comunicação | Sim |
| UC04 Gerenciar livros | `CadastrarLivro`, `AtualizarLivro`, `RemoverLivro`; `Livro.AtualizarDados` | Classes | Não (seção 7) |
| UC05 Gerenciar exemplares | `CadastrarExemplar`, `RemoverExemplar`, `BuscarExemplar`; `Livro.AdicionarExemplar` | Classes | Não (seção 7) |
| UC06 Gerenciar membros | `CadastrarMembro`, `AtualizarMembro`, `RemoverMembro`, `BuscarMembro`; `Membro` e subclasses | Classes | Não (seção 7) |
| UC07 Registrar empréstimo | `RegistrarEmprestimo`, `ContarEmprestimosAtivos`; `Membro.LimiteEmprestimos`; `Exemplar.MarcarEmprestado`; `Emprestimo`; `Reserva.Atender` | Sequência e comunicação | Sim |
| UC08 Registrar devolução | `RegistrarDevolucao`, `LocalizarEmprestimoAtivo`, `ReservaAtivaMaisAntiga`; `Emprestimo.Encerrar` e `CalcularDiasAtraso`; `Multa.CalcularValor` | Sequência e comunicação | Sim |
| UC09 Pagar multa | `BuscarMulta`, `RegistrarPagamentoMulta`; `Multa.MarcarComoPaga` | Classes | Sim |
| UC10 Gerenciar reservas | `ListarReservas`, `CancelarReserva`; `Reserva.Cancelar` | Classes | Sim |
| UC11 Atualizar condição do exemplar | `BuscarExemplar`; `Exemplar.AlterarEstado` | Classes | Sim |
| UC12 Consultar empréstimos e multas | `ListarEmprestimos`, `ListarMultas` | Classes | Sim |

Os casos UC03, UC07 e UC08 têm sequência e comunicação, como pede o enunciado. Os demais estão cobertos pelo diagrama de classes.

## 4. Como o código implementa o modelo

**Herança e polimorfismo.** `Membro` é abstrata, com `Aluno`, `Professor` e `Funcionario`. As propriedades abstratas `LimiteEmprestimos` e `PrazoDias` são sobrescritas em cada subclasse, e a `Biblioteca` usa `membro.LimiteEmprestimos` sem saber o tipo concreto. Hoje os três tipos retornam os mesmos valores (suposição R1 e R3 do TP1), mas o polimorfismo permite mudar isso sem alterar a `Biblioteca`. O tipo do membro, que no TP1 era um atributo, virou hierarquia de classes.

**Construtores e visibilidade.** O construtor de `Membro` é `protected`, então só as subclasses o chamam. O de `Exemplar` é `internal`: um exemplar só existe dentro de um livro, criado por `Livro.AdicionarExemplar` (composição). Os métodos auxiliares da `Biblioteca` (`IsbnJaExiste`, `CodigoPatrimonioJaExiste`, `MatriculaJaExiste`, `MembroTemExemplarEmprestado`) são `private`.

**Encapsulamento.** Todos os campos são `private`, com propriedades somente de leitura (`=>`). Mudam de estado apenas por métodos (`Encerrar`, `MarcarEmprestado`, `Atender`, `Cancelar`, `MarcarComoPaga`, `AlterarEstado`). `Livro.Exemplares` é `IReadOnlyList`, e os métodos `Listar*` da `Biblioteca` devolvem cópias da lista, para o `Menu` não alterar as coleções por fora. Os valores fixos (14 dias, 3 empréstimos, R$ 2,00 e R$ 50,00) estão na classe estática `Parametros` (RNF12).

**Exceções.** Todas herdam de `BibliotecaException`, que herda de `Exception`. São dez: `MembroInvalidoException`, `LivroNaoEncontradoException`, `LimiteEmprestimosException`, `ExemplarIndisponivelException`, `RegistroDuplicadoException`, `ExemplarNaoEncontradoException`, `SemEmprestimoAtivoException`, `ReservaNaoPermitidaException`, `EntradaInvalidaException` e `RemocaoNaoPermitidaException`. O `Menu` captura só a `BibliotecaException`, mostra o motivo (RNF06) e volta ao menu sem encerrar (RNF10).

**Coleções.** `List<T>` na `Biblioteca` (livros, membros, empréstimos, reservas e multas) e no `Livro` (exemplares). As buscas são `foreach` com comparação por referência de objeto. Na regra "tudo ou nada" (RNF09), cada operação valida tudo antes de alterar qualquer coisa, e os contadores de código só avançam depois das validações.

## 5. Fluxos de recusa que os diagramas omitem

Os diagramas mostram o fluxo principal e os alternativos mais importantes. Os demais seguem o mesmo padrão (a `Biblioteca` lança uma exceção e o `Menu` mostra a mensagem) e estão aqui:

| Fluxo (TP1) | Exceção lançada |
|---|---|
| UC03 A1 membro sem cadastro válido | `MembroInvalidoException` |
| UC03 A2 todos os exemplares disponíveis | `ReservaNaoPermitidaException` |
| UC03 A4 livro não encontrado | `Menu`: mensagem "Nenhum livro encontrado." (busca vazia); `Biblioteca`: `LivroNaoEncontradoException` se o livro não estiver cadastrado |
| UC07 A1 membro sem cadastro válido | `MembroInvalidoException` |
| UC07 A3 exemplar já emprestado | `ExemplarIndisponivelException` |
| UC07 A4 exemplar Danificado ou Indisponível | `ExemplarIndisponivelException` |
| UC07 A6 exemplar não cadastrado | `ExemplarNaoEncontradoException` |
| UC08 A1 exemplar sem empréstimo ativo | `SemEmprestimoAtivoException` |
| UC08 A3 exemplar devolvido com dano | `Menu` pergunta o dano e chama `Exemplar.AlterarEstado` depois da devolução registrada |
| UC08 A4 exemplar não cadastrado | `ExemplarNaoEncontradoException` |
| UC08 data de devolução antes da retirada (suposição do TP1) | `EntradaInvalidaException` |

## 6. Divergências entre o modelo e o código

| # | Divergência | Onde | Motivo |
|---|---|---|---|
| 1 | `Menu` é fronteira e fica fora do diagrama de classes | Menu | Separar entrada e saída das regras (RNF13) |
| 2 | Métodos acrescentados ao diagrama de classes durante a implementação: `AtualizarMembro`, `IsbnJaExiste`, `CodigoPatrimonioJaExiste` e `MatriculaJaExiste` | Biblioteca | Necessários para RF06, RF08 e RF02/RF04. O diagrama foi alterado antes do código |
| 3 | O diagrama de sequência do UC07 (mensagem 9.6) mostra `Exemplar.PodeSerEmprestado()`, mas a `Biblioteca` não chama esse método: verifica `Disponibilidade` e `EstadoConservacao` separadamente | Biblioteca.RegistrarEmprestimo | Para dar mensagens diferentes nos fluxos A3 e A4. O método continua em `Exemplar` e no diagrama de classes, sem uso. **Ainda não refletido no diagrama de sequência** |
| 4 | O diagrama de sequência do UC08 não mostra a validação "data de devolução anterior à retirada" | Biblioteca.RegistrarDevolucao | Suposição do TP1, tratada como entrada inválida. **Não refletido no diagrama** |
| 5 | `RemoverExemplar` usa `Disponibilidade == Emprestado` como sinal de empréstimo ativo, em vez de procurar o empréstimo | Biblioteca | A disponibilidade guardada já representa isso (TP1, estados e situações, item 2) |
| 6 | Exemplar novo sempre começa como Bom e Disponível. O RF03 do TP1 previa informar o estado no cadastro | Exemplar | O estado é alterado depois por `AlterarEstado` (RF37, RF38) |
| 7 | Datas são parâmetros dos métodos (`dataRetirada`, `dataDevolucao`, `dataReserva`). O RF16 diz "data corrente" | Biblioteca, Menu | O domínio não lê o relógio, o que permite testar atrasos. O `Menu` usa a data de hoje quando o usuário aperta Enter |
| 8 | No UC03, o fluxo A4 ficou simplificado: busca sem resultado volta ao menu, sem pedir outro termo | Menu | Simplicidade. O usuário pode tentar de novo pela opção |
| 9 | No UC08 A3, o dano é aplicado depois do `RegistrarDevolucao` ter sucesso, e não antes do passo 6 | Menu | Se a devolução fosse recusada, o exemplar não ficaria alterado (RNF09) |
| 10 | `Parametros`: o diagrama marca `{static}`, e no código é uma classe estática com `const` | Parametros | Equivalente em C# |
| 11 | A classe `Exemplar` está no arquivo `Exemplares.cs` | Dominio | Nome de arquivo, sem efeito no modelo |
| 12 | O `Menu` chama `BuscarMembro` no começo do UC03 e do UC07, como nos diagramas, mas só para mostrar os dados (a regra continua dentro da `Biblioteca`) | Menu | Seguem as sequências |
| 13 | Exceções: o modelo inicial previa menos classes; chegaram a dez | Excecoes | Cada recusa distinta ganhou sua exceção |

Itens 3 e 4: o modelo ainda mostra o que o código não faz exatamente. Fica registrado aqui como pendência de atualização dos diagramas de sequência.

## 7. Fora do escopo do TP2

As telas de administração (cadastrar, atualizar e remover livro, exemplar e membro pelo `Menu`) não foram feitas no TP2 e ficam para o TP3. Os métodos correspondentes existem na `Biblioteca`, estão no diagrama de classes e foram testados. Falta só a camada de interface. Detalhes em `docs/TP2/FORA_DO_ESCOPO.md`.

## 8. Como verifiquei

- **Teste automatizado temporário.** Escrevi um `Program.cs` de teste que chamava a `Biblioteca` direto e comparava resultados. Ele foi crescendo a cada etapa e terminou com 164 verificações, todas aprovadas. Não é teste automatizado de verdade (ainda não vi testes em C#), e por isso não faz parte do projeto entregue. A cópia está em `docs/TP2/testes/`.
- **Roteiro manual do Menu.** Rodei o programa e conferi, passo a passo, as mensagens esperadas: 9 passos no menu do Membro (consulta, disponibilidade e reserva), 11 passos mais 2 casos extras no UC07 e UC08 (inclusive multa junto com dano) e 4 blocos nas opções de consultas, multa, reservas e estado do exemplar. Todos bateram.
- **Referência cruzada com os diagramas.** Antes de cada etapa, conferi com `Select-String` os métodos e a ordem das chamadas contra os `.puml`.