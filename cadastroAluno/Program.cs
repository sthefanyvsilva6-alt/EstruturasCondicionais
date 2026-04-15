using System;

class Program
{
    static  void Main()
    {
        //Declara variavel para armazenar o nome
        String nome;

        //declara variavel para armazenar idade
        int idade;

        //declara variavel para armazenar serie
        int serie;

        //declara variavel para ra
        int ra;

        //declara variavel para email
        String email;

        //pede para usuario informar o nome
        Console.Write("informe seu nome");

        nome = Console.ReadLine();

        //pede para usuario informar a idade
        Console.WriteLine("informe a sua idade");
        idade = int.Parse(Console.ReadLine()); // Le e converte para numero

        //pede para usuario informar a serie
        Console.WriteLine("informe a sua serie");
        serie = int.Parse(Console.ReadLine()); // Le e converte para numero

        //pede para usuario informar o ra
        Console.WriteLine("informe o seu ra");
        ra = int.Parse(Console.ReadLine());

        //pede para imformar o email
        Console.Write("informe o seu email");
        email = Console.ReadLine(); 

        //Mostra o resultado
        Console.WriteLine("---informaçoes---");
        Console.WriteLine("Nome" + nome);
        Console.WriteLine("Idade" + idade);
        Console.WriteLine("Serie" + serie);
        Console.WriteLine("Email" + email);
        Console.WriteLine("Ra" + ra);
        //aguarde a tecla
        Console.ReadKey();
        }
}
        
        