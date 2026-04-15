Console.Write("Qual a temperatura da estufa?");
double temperatura = double.Parse(Console.ReadLine());

if ( temperatura >= 30)
{
    Console.WriteLine(" Ligar ventilador! ");
}
else
{
    Console.WriteLine("Temeratura OK ");
}