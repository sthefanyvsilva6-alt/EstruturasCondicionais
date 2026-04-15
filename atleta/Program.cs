Console.Write("Digite a idade do atleta");
int idade = int.Parse(Console.ReadLine());

if ( idade >= 18 )
{
Console.Write("Categoria ADULTO");
}
else if ( idade >= 13)
{
    Console.Write("Categoria JUVENIL");
}
else if ( idade >= 5 )
{
    Console.Write("Categoria INFANTIL");
}
else
{
    Console.Write("Idade insuficiente para competir");
}