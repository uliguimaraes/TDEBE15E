class Exercicio10
{
    public static void Executar()
    {
        List<int> numeros = new List<int> { 8, 3, 15, 1, 9, 6, 2, 11 };

        // Lista original
        Console.WriteLine("Lista original:");
        foreach (int n in numeros)
        {
            Console.Write(n + " ");
        }

        Console.WriteLine();

        // Ordenando
        numeros.Sort();

        // Lista ordenada
        Console.WriteLine("Lista ordenada:");
        foreach (int n in numeros)
        {
            Console.Write(n + " ");
        }

        Console.WriteLine();

        // Busca
        Console.Write("Digite um número para buscar: ");

        if (int.TryParse(Console.ReadLine(), out int busca))
        {
            int posicao = numeros.IndexOf(busca);

            if (posicao != -1)
            {
                Console.WriteLine($"Número encontrado na posição: {posicao}");
            }
            else
            {
                Console.WriteLine("Número não encontrado na lista.");
            }
        }
        else
        {
            Console.WriteLine("Entrada inválida!");
        }
    }
}