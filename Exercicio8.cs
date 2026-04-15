class Exercicio8
{
    public static void Executar()
    {
        List<string> nomes = new List<string>
        { "Ana", "Carlos", "Ana", "Beatriz", "Carlos", "Diana", "Ana" };

        List<string> nomesSemRepeticao = new List<string>();

        foreach (string nome in nomes)
        {
            if (!nomesSemRepeticao.Contains(nome))
            {
                nomesSemRepeticao.Add(nome);
            }
        }

        Console.WriteLine("Lista sem duplicatas:");
        foreach (string nome in nomesSemRepeticao)
        {
            Console.WriteLine(nome);
        }
    }
}