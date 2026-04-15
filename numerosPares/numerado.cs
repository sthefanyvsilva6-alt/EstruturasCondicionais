using System;
namespace Armario
{
    
    class Program
    {
        static void Main(string[] args)
        {
            string[] nomes = new string[3];

            Console.Write("Digite o primeiro nome");
            nomes[0] = Console.ReadLine();

            Console.Write("Digite o segundo nome");
            nomes[1] = Console.ReadLine();

            Console.Write("Digite o terceiro nome");
            nomes[2] = Console.ReadLine();

            Console.WriteLine($"Os nomes guardados foram: \n {nomes[0]} {nomes[1]} {nomes[2]}");
        }
    }
    
}
    
