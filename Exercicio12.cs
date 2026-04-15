class Exercicio12
{
    public static void Executar()
    {
        List<Produto> produtos = new List<Produto>
        {
            new Produto { Nome = "Mouse", Preco = 50.0, Quantidade = 10 },
            new Produto { Nome = "Teclado", Preco = 120.0, Quantidade = 5 },
            new Produto { Nome = "Monitor", Preco = 900.0, Quantidade = 3 },
            new Produto { Nome = "Headset", Preco = 200.0, Quantidade = 7 },
            new Produto { Nome = "Webcam", Preco = 150.0, Quantidade = 2 }
        };

        // Exibir produtos
        Console.WriteLine("Lista de produtos:");
        foreach (var p in produtos)
        {
            Console.WriteLine($"{p.Nome} - R$ {p.Preco} - Qtd: {p.Quantidade}");
        }

        // Valor total do estoque
        double totalEstoque = 0;
        foreach (var p in produtos)
        {
            totalEstoque += p.Preco * p.Quantidade;
        }
        Console.WriteLine($"Valor total em estoque: R$ {totalEstoque}");

        // Produto mais caro
        Produto maisCaro = produtos[0];
        foreach (var p in produtos)
        {
            if (p.Preco > maisCaro.Preco)
            {
                maisCaro = p;
            }
        }
        Console.WriteLine($"Produto mais caro: {maisCaro.Nome}");

        // Produto com menor estoque
        Produto menorEstoque = produtos[0];
        foreach (var p in produtos)
        {
            if (p.Quantidade < menorEstoque.Quantidade)
            {
                menorEstoque = p;
            }
        }
        Console.WriteLine($"Produto com menor estoque: {menorEstoque.Nome}");
    }
}