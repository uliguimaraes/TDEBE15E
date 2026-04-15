class Exercicio6
{
    public static void Executar()
    {
        // Lista com 3 itens iniciais
        List<string> compras = new List<string> { "Arroz", "Feijão", "Leite" };

        // Adicionando 2 itens
        compras.Add("Pão");
        compras.Add("Café");

        // Removendo 1 item
        compras.Remove("Feijão");

        // Exibindo a lista
        Console.WriteLine("Lista de compras:");
        foreach (string item in compras)
        {
            Console.WriteLine("- " + item);
        }

        // Exibindo quantidade total
        Console.WriteLine("Total de itens: " + compras.Count);
    }
}