class Exercicio15
{
    public static void Executar()
    {
        // Array fixo de disciplinas
        string[] disciplinas = { "Matemática", "Português", "História", "Geografia", "Física" };

        // Dicionário: disciplina -> lista de notas
        Dictionary<string, List<double>> notasPorDisciplina = new Dictionary<string, List<double>>();

        // Preenchendo com dados de exemplo
        notasPorDisciplina["Matemática"] = new List<double> { 8.5, 7.0, 9.2 };
        notasPorDisciplina["Português"] = new List<double> { 6.5, 8.0, 7.5, 9.0 };
        notasPorDisciplina["História"] = new List<double> { 7.0, 6.8 };
        notasPorDisciplina["Geografia"] = new List<double> { 8.0, 8.5, 7.5 };
        notasPorDisciplina["Física"] = new List<double> { 5.5, 6.0, 7.0 };

        Console.WriteLine("=== RELATÓRIO FINAL ===\n");

        foreach (string disciplina in disciplinas)
        {
            List<double> notas = notasPorDisciplina[disciplina];

            double soma = 0;
            double maior = notas[0];
            double menor = notas[0];

            foreach (double nota in notas)
            {
                soma += nota;

                if (nota > maior)
                    maior = nota;

                if (nota < menor)
                    menor = nota;
            }

            double media = soma / notas.Count;

            Console.WriteLine($"Disciplina: {disciplina}");
            Console.WriteLine($"Quantidade de alunos: {notas.Count}");
            Console.WriteLine($"Maior nota: {maior}");
            Console.WriteLine($"Menor nota: {menor}");
            Console.WriteLine($"Média: {media:F2}");
            Console.WriteLine("-----------------------------");
        }
    }
}