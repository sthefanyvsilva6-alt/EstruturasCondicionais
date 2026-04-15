using System;

public class VetorcomFor
{
    public static void Main()
    {
        int[] numeros = {10,20,30};
        int posicao = 2;

        Console.WriteLine($"Direto na Posicao [{posicao}] esta ao valor: {numeros[1]}");

        Console.WriteLine("\n usando FOR: ");

        for (int i = 0; i < numeros.Length; i++)
        {
            Console.WriteLine($"Posicao[{i}] tem o valor: {numeros[i]}");

        }
    }
}