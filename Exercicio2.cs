class Exercicio2
{
    public static void Executar()
    {
        double[] temperaturas = { 22.5, 24.0, 21.8, 23.2, 25.1, 20.9 };

        double soma = 0;

        for (int i = 0; i < temperaturas.Length; i++)
        {
            soma += temperaturas[i];
        }

        double media = soma / temperaturas.Length;

        System.Console.WriteLine("Soma: " + soma);
        System.Console.WriteLine("Média: " + media);
    }
}