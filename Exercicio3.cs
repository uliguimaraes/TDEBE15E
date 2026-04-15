class Exercicio3
{
    public static void Executar()
    {
        int[] numeros = { 12, 5, 8, 21, 3, 17, 9, 14 };

        int maior = numeros[0];
        int menor = numeros[0];

        for (int i = 1; i < numeros.Length; i++)
        {
            if (numeros[i] > maior)
            {
                maior = numeros[i];
            }

            if (numeros[i] < menor)
            {
                menor = numeros[i];
            }
        }

        Console.WriteLine("Maior valor: " + maior);
        Console.WriteLine("Menor valor: " + menor);
    }
}