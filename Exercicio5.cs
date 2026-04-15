class Exercicio5
{
    public static void Executar()
    {
        int[] numeros = { 10, 7, 4, 3, 8, 15, 2, 9, 6, 11 };

        int pares = 0;
        int impares = 0;

        for (int i = 0; i < numeros.Length; i++)
        {
            if (numeros[i] % 2 == 0)
            {
                pares++;
            }
            else
            {
                impares++;
            }
        }

        Console.WriteLine("Quantidade de pares: " + pares);
        Console.WriteLine("Quantidade de ímpares: " + impares);
    }
}