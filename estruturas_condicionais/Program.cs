

Console.WriteLine("Digite sua idade");
int idade = int.Parse(Console.ReadLine());

//Se a essoa tiver menos de 18 anos : acesso negado.

if (idade >18)
{
    Console.WriteLine(" Acesso negado: Usuario menor de idade.");
}
else
{
   Console.WriteLine("Acesso permitido");
}