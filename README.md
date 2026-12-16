# Sistema de Gestão de Biblioteca Universitária

Projeto de Bloco: Desenvolvimento Back-End. Entregas TP1 e TP2.

| | |
|---|---|
| **Aluno** | Nickolas Alexandre de Oliveira Ferraz |
| **Instituição** | Instituto Infnet |
| **Disciplina** | Desenvolvimento Back-End |
| **Turma** | 2026T4 |
| **Professor** | Orlando Guilarte |

## Sobre o projeto

Sistema para gerenciar o acervo, os membros, os empréstimos, as reservas e as multas de uma biblioteca universitária. O projeto é desenvolvido em C# (.NET 10) ao longo do semestre, em várias entregas.

## Entregas

**TP1: requisitos e ambiente.** Requisitos funcionais (RF01 a RF38) e não funcionais (RNF01 a RNF15), com matriz de rastreabilidade das regras de negócio R1 a R12. Diagrama de casos de uso (12 casos de uso, 2 atores) e detalhamento de três cenários: realizar reserva, registrar empréstimo e registrar devolução com multa. Justificativa de escopo, com as suposições adotadas. Ambiente em C# com .NET 10 e programa de console sem classes de domínio.

**TP2: modelagem orientada a objetos e implementação.** Diagrama de classes, diagramas de sequência e de comunicação (UC03, UC07 e UC08) e relatório de rastreabilidade entre o modelo e o código. Implementação em C# com herança, polimorfismo, encapsulamento, exceções próprias e coleções, e um programa de console com menu para os perfis de Bibliotecário e Membro.

## Vídeo de demonstração

Vídeo do TP2 (até 5 minutos), com o programa em execução e a explicação de como o código implementa o modelo de classes: https://youtu.be/zO04i9PcLyE (o mesmo link está em link-yt.txt).

## Estrutura do repositório

```
docs/
├── TP1/
│   ├── Projeto_de_Bloco_TP1.pdf    documento completo do TP1
│   ├── casos-de-uso/               diagrama de casos de uso (.drawio e .png)
│   └── ambiente/                   prints do ambiente de desenvolvimento
└── TP2/
    ├── Projeto_de_Bloco_TP2.pdf    PDF da entrega (capa, relatório e diagramas)
    ├── relatorio-rastreabilidade.md  relatório, em texto
    ├── FORA_DO_ESCOPO.md           o que ficou para o TP3
    ├── diagramas/                  diagrama de classes, sequência e comunicação (.puml e .png)
    └── testes/                     programa de teste temporário usado na verificação do domínio
src/
├── BibliotecaTP1/                  programa de console do TP1
└── BibliotecaTP2/
    ├── BibliotecaTP2.Dominio/      entidades, enumerações, exceções e a fachada Biblioteca
    └── BibliotecaTP2.App/          Program.cs (dados de exemplo) e Menu.cs
USO_DE_IA.md                        declaração de uso de IA (TP1 e TP2)
link-yt.txt                         link do vídeo do TP2
```

## Como executar (TP2)

Requisito: [.NET 10 SDK](https://dotnet.microsoft.com/download).

```
dotnet run --project src/BibliotecaTP2/BibliotecaTP2.App
```

Também é possível abrir `src/BibliotecaTP2/BibliotecaTP2.slnx` no Visual Studio e executar o projeto `BibliotecaTP2.App` com Ctrl+F5.

O programa abre com a escolha do perfil (a identificação do Bibliotecário é simulada):

**Bibliotecário**
1. Registrar empréstimo (UC07)
2. Registrar devolução, com multa por atraso e dano (UC08)
3. Consultar empréstimos (UC12)
4. Consultar multas (UC12)
5. Pagar multa (UC09)
6. Gerenciar reservas (UC10)
7. Alterar estado de exemplar (UC11)

**Membro**
1. Consultar acervo (UC01)
2. Verificar disponibilidade de livro (UC02)
3. Realizar reserva (UC03)

As datas são digitadas em `dd/MM/aaaa`, e Enter usa a data de hoje. Recusas aparecem com o motivo, sem encerrar o programa. Os dados ficam só em memória.

## Dados de exemplo

O `Program.cs` carrega estes dados ao iniciar:

| Tipo | Dados |
|---|---|
| Membros | Ana Souza (`1001`, Aluno), Carlos Lima (`2001`, Professor), Marta Dias (`3001`, Funcionário) |
| Livros e exemplares | Dom Casmurro (`PAT-001`, `PAT-002`), Algoritmos (`PAT-003`, `PAT-004`), Redes de Computadores (`PAT-005`) |
| Empréstimos | `PAT-002` com a Ana, retirado há 20 dias (já em atraso); `PAT-003` com o Carlos, retirado há 3 dias |

## Regras implementadas

Os valores estão centralizados na classe `Parametros`.

| Regra | Valor |
|---|---|
| Prazo de devolução | 14 dias |
| Limite de empréstimos ativos | 3 por membro |
| Multa por dia de atraso | R$ 2,00 |
| Teto da multa | R$ 50,00 por empréstimo |

Devolução até o último dia do prazo não gera multa; o atraso conta a partir do dia seguinte.

## Próximas entregas

O TP2 não inclui as telas de administração (cadastrar, atualizar e remover livro, exemplar e membro pelo menu). Os métodos existem na classe `Biblioteca`, e as telas ficam para o TP3 (detalhes em `docs/TP2/FORA_DO_ESCOPO.md`). Seguem também persistência de dados, API e interface. Ficaram fora desde o TP1 a renovação de empréstimos, a consulta do membro aos próprios empréstimos e multas, o bloqueio por multa pendente, a notificação de reservas e a autenticação.

## Uso de IA

A declaração de uso de IA está em `USO_DE_IA.md`.