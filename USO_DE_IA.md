# Declaração de Uso de IA

Aluno: Nickolas Alexandre de Oliveira Ferraz
Disciplina: Desenvolvimento Back-End | Projeto de Bloco (TP1 e TP2)

Ferramenta utilizada: Claude (Anthropic), como guia de estudo e revisão. O uso em cada entrega está descrito abaixo, separado por TP.

---

# TP1

Data: 17/11/2026

A análise do domínio, as decisões do projeto, os documentos e o código C# foram feitos por mim. A IA foi usada como apoio, conforme descrito abaixo.

## Em que a IA me ajudou

1. **Organização do projeto em etapas.** Para entender como separar o trabalho em fases e etapas (requisitos, casos de uso, diagrama, ambiente, programa e entrega), de forma mais simples de acompanhar.
2. **Revisão de cada etapa.** Eu escrevia cada parte e pedia a revisão, para saber se estava no caminho certo. A IA apontou lacunas, inconsistências (por exemplo, referências cruzadas entre regras e requisitos) e erros de digitação, e eu fiz as correções.
3. **Uso da ferramenta draw.io.** Orientação sobre como montar o diagrama de casos de uso (atores, fronteira do sistema, associações), ajustar as linhas e exportar a imagem.
4. **Sintaxe de trechos em C#.** Como estou começando em C#, pedi ajuda com a sintaxe de alguns trechos, sempre explicando o que cada um faz. O mais complicado foi a leitura e validação de datas na função `LerData` (`Program.cs`): o uso de `DateTime.TryParseExact` com o formato `dd/MM/yyyy`, `CultureInfo.InvariantCulture` e `DateTimeStyles.None`. Também recebi ajuda para entender o escopo de variáveis (declarar a variável antes do `if` e atribuir dentro dos blocos), o `switch` com texto, o tipo `string?` e a organização do menu em uma função por opção.
5. **Organização do documento.** Onde colocar cada seção no PDF, a ordem das seções, a estrutura de pastas do repositório (`docs/` e `src/`) e como identificar os arquivos.

## Outros apoios (registrados por transparência)

- **Justificativa de Escopo:** a IA redigiu um rascunho do texto, a partir das decisões e listas que eu já havia definido no documento, e eu o incluí no PDF.
- **Valores adotados nas suposições:** a IA sugeriu o valor da multa (R$ 2,00 por dia, com teto de R$ 50,00) e a igualdade de prazo e limite entre os tipos de membro. Eu adotei essas decisões.
- **Esqueletos de código:** a IA indicou a estrutura de alguns trechos (laço do menu, `switch`, função de leitura de data). A implementação das funções de negócio (prazo, atraso, multa e limite) foi escrita por mim.
- **README e mensagens de commit:** o texto do README e as sugestões de mensagem de commit foram gerados pela IA.
- **Ajustes no PDF final:** correção de autor e título nas propriedades do arquivo, do subtítulo da capa e de um erro de digitação em uma legenda, feitos pela IA por script, a meu pedido.

---

# TP2

Data: 11/12/2026

No TP2 mantive o mesmo modo de trabalho do TP1: a IA me dizia o que criar em cada etapa e por quê, explicava os conceitos novos de C#, e eu escrevia o código, colava para revisão e corrigia o que ela apontava. As decisões de modelagem e de escopo foram aprovadas por mim, uma a uma. As exceções a esse modo estão na seção "Onde a IA produziu o conteúdo", e a principal é o relatório de rastreabilidade.

## Em que a IA me ajudou

1. **Plano em etapas.** Divisão do TP2 em 22 etapas e 5 fases (preparação, modelo de classes, diagramas de interação, implementação e entrega), com um checklist para acompanhar.
2. **Modelo de classes.** A IA propôs as decisões de modelagem, sempre com o motivo, e eu aprovei: `Membro` abstrata com `Aluno`, `Professor` e `Funcionario`; `Biblioteca` como fachada; `Livro` com `Exemplar` em composição; classe `Parametros` com os valores fixos; hierarquia de exceções a partir de `BibliotecaException`. Também me explicou a sintaxe do PlantUML, usado nos diagramas.
3. **Implementação em C#.** Para cada classe, a IA me disse quais atributos, construtores e métodos criar, e o que eu deveria observar para saber que estava pronto. Eu escrevi o código das classes de domínio (`Livro`, `Exemplar`, `Membro` e subclasses, `Emprestimo`, `Reserva`, `Multa`, `Parametros`, enumerações, exceções e `Biblioteca`) e do `Menu`.
4. **Revisão de código.** Eu colava cada etapa e a IA apontava erros, que eu corrigia. Foram, por exemplo, uma variável usada sem existir, uma lista em que faltava o `Add`, uma comparação feita com o campo errado, uma validação aplicada nos valores antigos em vez dos novos, e `lista == null` onde o correto era `lista.Count == 0`.
5. **Conceitos de C# que aprendi com a ajuda dela.** Propriedades somente de leitura (`=>`), classes abstratas e propriedades `abstract`/`override`, construtor `protected` e `internal`, tipos anuláveis (`Reserva?`), `int.TryParse`, operador ternário, `foreach` e `IReadOnlyList`.
6. **Verificação.** Roteiros de teste manual do menu, que eu executei e cujas saídas conferi com a IA.

## Onde a IA produziu o conteúdo

- **Relatório de rastreabilidade.** Aqui mudei o modo de trabalho, de comum acordo com a IA: ela escreveu o rascunho completo, lendo os diagramas e o código do meu repositório no GitHub. Eu revisei, aprovei e fiz um ajuste de palavra. Cada divergência listada no relatório foi conferida pela IA contra o código e os diagramas.
- **Linhas do diagrama de classes:** os métodos `IsbnJaExiste` e `CodigoPatrimonioJaExiste` foram passados prontos pela IA, e eu os inseri no `.puml`.
- **Programa de teste temporário:** o `Program.cs` com as 164 verificações do domínio foi gerado pela IA. Eu o executei e usei os resultados para corrigir meu código. Ele não faz parte do projeto entregue, e a cópia está em `docs/TP2/testes/`.
- **Arquivos de apoio e entrega:** a IA redigiu o `FORA_DO_ESCOPO.md`, o texto do `README.md`, esta declaração (a partir do meu pedido), o roteiro de pontos de fala do vídeo e as mensagens de commit. A IA também montou o PDF final (capa, relatório e diagramas) por script. O vídeo é gravado e narrado por mim.

## Decisões minhas

A divisão do trabalho em que eu escrevo o código; a escolha de deixar a administração de acervo e membros pelo menu para o TP3; a decisão de manter registradas, sem alterar os diagramas, as divergências do relatório; e a aprovação de cada decisão de modelagem.