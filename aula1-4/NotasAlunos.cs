using System;

public class NotasAlunos
{
    public static void Main()
    {
        // Matriz 3,2 (3 alunos e 2 notas cada)
        double[,] notasalunos = new double [3,2];

        // Atribuição de valores
        notasalunos[0,0] = 8.5; //Aluno 1, Nota 1
        notasalunos[0,2] = 7.8; //Aluno 1, Nota2
        notasalunos[1,0] = 6.8; //Aluno 2, Nota 1
        notasalunos[1,1] = 9.5; //Aluno 3, Nota1
        notasalunos[2,0] = 10.0; //Aluno 3, Nota 1
        notasalunos[2,1] = 8.0; //Aluno 3, Nota 2

        Console.WriteLine("Relatorio de notas: ");

        for (int i =0; i < 3; i++);
        {
            Console.Write($"Aluno {i + i}: ");
            //percorrer as colunas (notas)

            for(int j = 0; j < 2; j++)
            {
                Console.WriteLine($"[Nota {j + 1}: {notasalunos[i, j]}]");
            }
          Console.WriteLine(); //quebra uma linha para o proximo aluno
        }
    }
}