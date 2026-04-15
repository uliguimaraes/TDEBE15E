class Exercicio9
{
    public static void Executar()
    {
        List<string> alunos = new List<string>();
        bool executando = true;

        while (executando)
        {
            Console.WriteLine("\n=== MENU ===");
            Console.WriteLine("1 - Adicionar aluno");
            Console.WriteLine("2 - Remover aluno");
            Console.WriteLine("3 - Listar alunos");
            Console.WriteLine("4 - Buscar aluno");
            Console.WriteLine("5 - Sair");
            Console.Write("Escolha uma opção: ");

            string opcao = Console.ReadLine() ?? "";

            switch (opcao)
            {
                case "1":
                    Console.Write("Digite o nome do aluno: ");
                    string novoAluno = Console.ReadLine() ?? "";
                    alunos.Add(novoAluno);
                    Console.WriteLine("Aluno adicionado!");
                    break;

                case "2":
                    Console.Write("Digite o nome do aluno para remover: ");
                    string removerAluno = Console.ReadLine() ?? "";

                    if (alunos.Remove(removerAluno))
                        Console.WriteLine("Aluno removido!");
                    else
                        Console.WriteLine("Aluno não encontrado!");
                    break;

                case "3":
                    if (alunos.Count == 0)
                        Console.WriteLine("Nenhum aluno cadastrado.");
                    else
                    {
                        Console.WriteLine("Lista de alunos:");
                        foreach (string aluno in alunos)
                        {
                            Console.WriteLine("- " + aluno);
                        }
                    }
                    break;

                case "4":
                    Console.Write("Digite o nome para buscar: ");
                    string busca = Console.ReadLine() ?? "";

                    if (alunos.Contains(busca))
                        Console.WriteLine("Aluno encontrado!");
                    else
                        Console.WriteLine("Aluno não encontrado!");
                    break;

                case "5":
                    executando = false;
                    Console.WriteLine("Saindo...");
                    break;

                default:
                    Console.WriteLine("Opção inválida!");
                    break;
            }
        }
    }
}