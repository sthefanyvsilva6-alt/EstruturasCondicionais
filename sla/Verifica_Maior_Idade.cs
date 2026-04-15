//1. Entrada de dados
Console.Write("Digite sua idade");
int idade = int.Parse(Console.ReadLine());

//2 Decisao. Se a idade e 18 ou mais

if (idade >=18)
{
    Console.WriteLine("Voce e maiot de idade." + idade);
}

else
{
    Console.WriteLine("Voce e menor de idade." + idade);
}