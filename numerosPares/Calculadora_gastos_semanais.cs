using System;

class Program
{
    static void Main()
    {
        float [] posicoes = new float[5];
    
        
        int posicao = 0;
        float total = 0;
        

        while (posicao < 5 )
         {
        Console.WriteLine($"digite o valor do dia {posicao}: ");
        posicoes[posicao] = float.Parse(Console.ReadLine());

    
        total = total + posicoes[posicao];

        posicao++;
    }
    Console.WriteLine($" total dos gastos da semana de {total}");
    }
    
    }
