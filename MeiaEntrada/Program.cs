Console.Write("Digite sua idade");
int idade = int.Parse(Console.ReadLine());

//decisao. se a pessoa tiver menos de 18 anos, ela deve pagar apenas metade do preco

if (idade <=18)

{
    Console.WriteLine("voce tem direito a meia entrada");
    Console.WriteLine("o valor a ser pago e 15");
}
else
{
    Console.WriteLine("Voce nao tem direito a meia entrada");
    Console.WriteLine("O valor a ser pago e 45");
}
