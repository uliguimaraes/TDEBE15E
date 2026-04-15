class Exercicio14
{
    public static void Executar()
    {
        char[] palavraSecreta = { 'c', 'o', 'd', 'i', 'g', 'o' };
        List<char> letrasTentadas = new List<char>();

        int erros = 0;
        int maxErros = 6;
        bool venceu = false;

        while (erros < maxErros && !venceu)
        {
            Console.WriteLine("\nPalavra:");

            bool todasDescobertas = true;

            // Mostrar palavra com _ 
            foreach (char letra in palavraSecreta)
            {
                if (letrasTentadas.Contains(letra))
                {
                    Console.Write(letra + " ");
                }
                else
                {
                    Console.Write("_ ");
                    todasDescobertas = false;
                }
            }

            Console.WriteLine();

            if (todasDescobertas)
            {
                venceu = true;
                break;
            }

            // Pedir letra
            Console.Write("Digite uma letra: ");
            string? input = Console.ReadLine();
            if (string.IsNullOrEmpty(input))
            {
                Console.WriteLine("Entrada inválida!");
                continue;
            }
            char tentativa = char.Parse(input.ToLower());

            // Verificar se já tentou
            if (letrasTentadas.Contains(tentativa))
            {
                Console.WriteLine("Você já tentou essa letra!");
                continue;
            }

            letrasTentadas.Add(tentativa);

            // Verificar se existe na palavra
            bool acertou = false;

            foreach (char letra in palavraSecreta)
            {
                if (letra == tentativa)
                {
                    acertou = true;
                    break;
                }
            }

            if (acertou)
            {
                Console.WriteLine("Acertou!");
            }
            else
            {
                erros++;
                Console.WriteLine($"Errou! Tentativas restantes: {maxErros - erros}");
            }
        }
         // Resultado final
        if (venceu)
        {
            Console.WriteLine("\nParabéns! Você venceu!");
        }
        else
        {
            Console.WriteLine("\nVocê perdeu!");
            Console.Write("A palavra era: ");
            foreach (char letra in palavraSecreta)
            {
                Console.Write(letra);
            }
            Console.WriteLine();
        }
    }
}
