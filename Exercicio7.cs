class Exercicio7
{
    public static void Executar()
    {
        List<int> numeros = new List<int> { 10, -5, 8, -3, 0, 15, -7, 2, -1, 6 };

        List<int> positivos = new List<int>();
        List<int> negativos = new List<int>();

        foreach (int numero in numeros)
        {
            if (numero >= 0)
            {
                positivos.Add(numero);
            }
            else
            {
                negativos.Add(numero);
            }
        }

        Console.WriteLine("Números positivos:");
        foreach (int n in positivos)
        {
            Console.Write(n + " ");
        }

        Console.WriteLine();

        Console.WriteLine("Números negativos:");
        foreach (int n in negativos)
        {
            Console.Write(n + " ");
        }

        Console.WriteLine();
    }
}