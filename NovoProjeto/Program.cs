using System;

class Program
{
    static void Main()
    {
    // declara variavel para armazenar o nome
    string nome;

      //Declara variavel para armazenar a idade
      int idade;

      //Pede para o usuario digitar o nome
      Console.Write("digite o seu nome")

      nome = Console.ReadLine();

  // Pede para o usuario digitar a idade
  Console.Write("Digite a sua idade");
  idade = int.Parse(Console.ReadLine()); // Le e converte para numero

   //Mostra o resultado
   Console.WriteLine("---RESULTADO---");
   Console.WriteLine("Nome" + nome);
   Console.WriteLine("Idade: "+ idade);

  // Aguarda tecla
  Console.ReadKey();
    }
}
