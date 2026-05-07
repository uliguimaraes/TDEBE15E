# TDEBE15E: Laboratório de Exercícios em C#

> Uma coletânea de 15 exercícios para praticar arrays, listas, dicionários, menus, buscas, ordenação, estoque e lógica de jogos no console.

## Visão geral

O **TDEBE15E** reúne exercícios de programação em C# organizados em classes separadas. O arquivo `Program.cs` executa cada atividade em sequência, funcionando como um roteiro de estudo. O projeto explora estruturas fundamentais da linguagem, incluindo arrays, `List<T>`, `Dictionary<TKey,TValue>`, `ArrayList`, laços, condicionais e entrada de dados.[1]

| Bloco | Temas praticados |
|---|---|
| Exercícios 1 a 5 | Arrays, soma, média, maior, menor, pares e ímpares. |
| Exercícios 6 a 10 | Listas, busca, remoção, ordenação e menus. |
| Exercícios 11 a 13 | Conversão entre array e lista, estoque e coleção heterogênea. |
| Exercício 14 | Jogo da forca com controle de tentativas. |
| Exercício 15 | Relatório de notas por disciplina com dicionário e listas. |

## Estrutura do projeto

Cada arquivo `ExercicioX.cs` possui um método `Executar()`. Essa escolha deixa o projeto organizado e torna simples testar, comentar ou evoluir uma atividade por vez.

```text
Program.cs
   ├── Exercicio1.Executar()
   ├── Exercicio2.Executar()
   ├── ...
   └── Exercicio15.Executar()
```

## Como executar

```bash
git clone https://github.com/uliguimaraes/TDEBE15E.git
cd TDEBE15E
dotnet run
```

## Destaques

O repositório demonstra evolução gradual: começa com manipulação de arrays e chega a desafios mais completos, como relatório de notas e jogo da forca. Por isso, ele funciona como um portfólio de fundamentos de programação.

## Referências

[1]: https://learn.microsoft.com/dotnet/csharp/ "C# documentation"
