# Fora do escopo do TP2 (a fazer no TP3)

Decisão de 11/12/2026: a administração de acervo e membros **pelo Menu** não foi implementada no TP2.

## O que ficou de fora
- Telas de administração no perfil Bibliotecário: cadastrar, atualizar e remover livro; cadastrar e remover exemplar; cadastrar, atualizar e remover membro (com confirmação antes de remover, RNF07).

## O que já existe
- A classe `Biblioteca` já implementa e valida todas essas operações (`CadastrarMembro`, `AtualizarMembro`, `RemoverMembro`, `CadastrarLivro`, `AtualizarLivro`, `RemoverLivro`, `CadastrarExemplar`, `RemoverExemplar`), com exceções de domínio e regra "tudo ou nada" (RNF09).
- Os métodos estão no diagrama de classes. O que falta é só a camada de interface (Menu).
- O programa de demonstração usa dados de exemplo carregados em `Program.cs`.

## Plano para o TP3
- Submenu "Administração" no perfil Bibliotecário, chamando os métodos acima.
- Cadastro de membro instanciando a subclasse conforme o tipo (Aluno, Professor, Funcionário).
- Reavaliar o escopo conforme o enunciado do TP3.