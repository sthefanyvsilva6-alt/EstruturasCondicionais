using System;
namespace temperaturas
{
    class Program
    {
        static void Main()
        {
            float[] climas = new float[3];
            Console.WriteLine("----Cadastro de temeraturas");

         Console.WriteLine("Qual a temperatura da cidade 1 ?");
           climas[0] = float.Parse(Console.ReadLine());

         if (climas[0] < 20)
        {
    Console.WriteLine("Cidade 1: esta frio");
        }
      else if (climas[0] >= 20 && climas[0] <=25)
            {
                Console.WriteLine("cidade 1: esta agradavel");
            }
            else
            {
                Console.WriteLine("cidade 1: esta quente");
            }

            Console.WriteLine("Qual a temperatura da cidade 2 ?");
           climas[1] = float.Parse(Console.ReadLine());

         if (climas[1] < 20)
        {
    Console.WriteLine("Cidade 1: esta frio");
        }
      else if (climas[1] <= 25)
            {
                Console.WriteLine("cidade 1: esta agradavel");
            }
            else
            {
                Console.WriteLine("cidade 1: esta quente");
            }

            Console.WriteLine("Qual a temperatura da cidade 3 ?");
           climas[2] = float.Parse(Console.ReadLine());

         if (climas[2] < 20)
        {
    Console.WriteLine("Cidade 1: esta frio");
        }
      else if (climas[2] <= 25)
            {
                Console.WriteLine("cidade 1: esta agradavel");
            }
            else
            {
                Console.WriteLine("cidade 1: esta quente");
            }
    }
}
}
