int temperatura;

Console.WriteLine("qual a temeperatura atual? ");
temperatura = int.Parse(Console.ReadLine());

if (temperatura <15)
{
    Console.Write("Ativar aquecedor");
}
else if (temperatura <25)
{
    Console.Write("temperatura ideal");
}
else
{
    Console.Write("Ativar resfriamento");
}