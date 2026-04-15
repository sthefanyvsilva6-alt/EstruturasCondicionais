int nota;

Console.WriteLine("qual sua nota final?");
nota = int.Parse(Console.ReadLine());

if (nota >90)
{
    Console.Write("Desempenho excelente ");
}
else if (nota >70)
{
    Console.Write("Desemenho satisfatorio ");
}
else
{
    Console.Write("Desempenho ainda nao atingido ");
}