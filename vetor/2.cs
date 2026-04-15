using System;
class Program
{
    static void Main()
    {
        //1. Definicao do vetor = guarda 5 medidas
        double[] medidas = new double[5];
        //2. Entrada de dados com FOR
        for (int i = 0; i <5; i++)
        {
            Console.WriteLine($"insira uma medida da {i + 1}° peca (em): ");
            medidas[i] = double.Parse(Console.ReadLine());
        
        //Verifica o valor dentro do vetor
        if (medidas[1] >= 10.0 && medidas[i] <= 10.5)
        {
            Console.WriteLine($"Pecas{1}: {medidas[i]}mm ->[APROVADO] ");
        }
        else
            {
                Console.WriteLine($" Pecas {i}: {medidas[i]}mm => ");
            }
        }
    }
}