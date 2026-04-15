using System.Collections;

class Exercicio13
{
    public static void Executar()
    {
        ArrayList lista = new ArrayList();

        lista.Add(10);
        lista.Add("texto");
        lista.Add(3.14);
        lista.Add(true);

        double soma = 0;

        try
        {
            foreach (var item in lista)
            {
                soma += Convert.ToDouble(item);
            }

            Console.WriteLine("Soma: " + soma);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Erro ao somar: " + ex.Message);
        }
    }
}