using System;
using System.Diagnostics.Contracts; //importa o namespace, que contem classes fundamentais com o console
namespace aulalogicasenai //define um nome para o projeto
{
    class Program //define uma classe chamada program
    {
        // o metodo Main e o ponto de entrada (entry point) do programa
        // e por aqui que o windows comeca a ler e executar o seu software.
        static void Main(string[] args)
        {
            //1. Declaraco do vetor (array) de 5 posicoes
            int[] numeros = new int[5];
            int contador = 0;

            Console.WriteLine("----ENTRADA DE DADOS WHILE (ENQUANTO)");
            // Estrutura de repeticao while
            while(contador < numeros.Length)
            {
                Console.WriteLine($"Digite o {contador + 1}° numero: ");

                //Converte.ToInt32 e necessario pois o console.ReadLine retorna string
                numeros[contador] = Convert.ToInt32(Console.ReadLine());
                contador++;
            }
            //3. estruturar uma repeticao for
            for(int i = 0; i < numeros.Length; i++)
            {
                //Se o resto da Divsao por 2 for 0, o numero e par
                if (numeros [i]% 2 == 0)
                {
                    Console.WriteLine($"O numero {numeros[i]} na posicao {+1} e par");
                }
            }
            Console.WriteLine("\nPressione qualquer tecla para encerrar---");
            Console.ReadKey();
        }
    }
}