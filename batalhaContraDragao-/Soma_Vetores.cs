using System;
public class SomaVetor
{
   public static void Main()
    {
        int[] numeros = new int [5];
        int posicao;


        //FOR para guardar os pedidos
        for (int i = 0; i < 5; i++)
        {
            Console.WriteLine($"Digite o numero da posicao {i}: ");
            numeros[i] = int.Parse(Console.ReadLine());
        }
        Console.WriteLine("\n----RELATORIO----");
        for(int i = 0; i < 5; i++)
        {
            if(posicao [i] < 10)
            {
                Console.WriteLine($" {i}: Repor");
            }

        }
    }
}