using System;

public class Vetor_recebendo_valor
{
    public static void Main()
    {
        int[] numeros = new int[5];
        int somas = 0;

        for (int i = 0; i < numeros.Length; i++);
        {
            Console.WriteLine($"Digite o valor para a posicao [{i}]");
            numeros[i] = int.Parse(Console.ReadLine());
            somas += numeros[i];

        }
        Console.WriteLine($" Soma total = {soma}");
        }
    }
