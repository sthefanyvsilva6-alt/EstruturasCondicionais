double  valorA;
double  valorB;
double valorC;

Console.WriteLine("Digite o valor do primeiro lado ");
 valorA = double.Parse(Console.ReadLine());

Console.WriteLine("Digite o valor so segund lado ");
 valorB = double.Parse(Console.ReadLine());

Console.WriteLine("Digite o valor do terceiro lado");
 valorC = double.Parse(Console.ReadLine());

if (valorA == valorB && valorB == valorC )
{
    Console.Write("Equilatero");
}
else if (valorA == valorB || valorB == valorC || valorA == valorC )
{
   Console.Write("isoceles");
}
else  
{
    Console.Write("escaleno");
}