class Exercicio4
{
    public static void Executar()
    {
        string[] palavras = { "C#", "é", "muito", "legal" };

        for (int i = palavras.Length - 1; i >= 0; i--)
        {
            Console.Write(palavras[i] + " ");
        }

        Console.WriteLine(); 
    }
}