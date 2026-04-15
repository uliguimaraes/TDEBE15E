class Exercicio11
{
    public static void Executar()
    {
        // Array inicial
        int[] numeros = { 1, 2, 3, 4, 5 };

        // Convertendo para List
        List<int> lista = new List<int>(numeros);

        // Adicionando novos elementos
        lista.Add(6);
        lista.Add(7);
        lista.Add(8);

        // Convertendo de volta para array
        int[] novoArray = lista.ToArray();

        // Exibindo o array final
        Console.WriteLine("Array final:");
        foreach (int n in novoArray)
        {
            Console.Write(n + " ");
        }

        Console.WriteLine();
    }
}