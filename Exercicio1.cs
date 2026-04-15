class Exercicio1
{
    public static void Executar()
    {
        int[] notas = { 8, 7, 9, 10, 6 };

        for (int i = 0; i < notas.Length; i++)
        {
            System.Console.WriteLine("Nota " + (i + 1) + ": " + notas[i]);
        }
    }
}