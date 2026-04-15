using System;
class Program
{
    

    static void Main()
    {
        string[] nomes = new string[5];
        double[] notas = new double[5];

        for (int i = 0; i < 5; i++)
        {
            Console.WriteLine($"---CADASTRO DO {i + 1}° Aluno---");
            Console.WriteLine("Nome: ");
            nomes[i] = Console.ReadLine();

            Console.Write($"Nota de {nomes[i]}:");
            notas[i] = double.Parse(Console.ReadLine());

            Console.WriteLine(); //Limha em branco para organizar
        }
        //exibicao dos dados
        Console.WriteLine("\n ==== BOLETIM ESCOLAR");
        for (int i = 0; i < 5; i++)
        {
            Console.WriteLine($"Aluno: {nomes[i]. PadRight (10)} | Notas: {notas[i]:FI}");
        }
    }
}