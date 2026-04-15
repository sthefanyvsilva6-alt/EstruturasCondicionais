int anos;

Console.WriteLine("quanto anos voce esta na empresa? ");
 anos = int.Parse(Console.ReadLine());

if (anos >10)
{
    Console.Write("Parabens! voce ganhou um bonus de 20%.");
}
else if (anos >5)
{
    Console.Write("Parabens! voce ganhou um bonus de 10%. ");
}
else 
{
    Console.Write("Parabens! voce ganhou um bonus de 5%");
}