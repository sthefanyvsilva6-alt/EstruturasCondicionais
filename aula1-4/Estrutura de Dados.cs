using System;
public class DadosMecanica
{
    public static void Main()
    {
    int[,] mecanica = new int[2,2];

   mecanica[0,0] = 15;
   mecanica[0,1] = 20;
   mecanica[1,0] = 10;
   mecanica[1,1] = 30;

    int auxiliar = mecanica[1,0] + mecanica [1,1];

    Console.WriteLine($"O total e {auxiliar}");

    }
}
    