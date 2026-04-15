using System;
class Program
{
    

    static void Main()
    {
        string[] nomes = new string[5];
        for (int i = 0; i < 5; i++)
        {
            Console.Write($"Digite o nome para posicao {i}: ");
            nomes[1] = Console.ReadLine();
        }
        Console.WriteLine("Qual posicao voce quer consultar? ");
        int posicao = int.Parse(Console.ReadLine());
        // retorna o valor do vetor
        Console.WriteLine($"Na posicao {posicao} esta o nome {nomes[posicao]}");
    }

}