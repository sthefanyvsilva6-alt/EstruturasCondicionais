
double altura;
double peso; 
double imc;

Console.WriteLine("informe seu peso");
peso = double.Parse(Console.ReadLine());

Console.WriteLine("informe sua altura");
altura = double.Parse(Console.ReadLine());

imc = altura * altura / altura;

if (imc <18.5)
{
    Console.Write("Abaixo do peso");
}
else if (imc <25)
{
    Console.Write("peso normal");
}
else
{
    Console.Write("Sobrepeso");
}