string exercicio;
int total;
int atual;

Console.Write("Digite o nome do exercicio: ");
exercicio = Console.ReadLine();

Console.Write("Quantas repeticoes");
total = int.Parse(Console.ReadLine());

for (atual = 1; atual <= total; atual++)
{
Console.WriteLine($"{exercicio} repeticao {atual} de {total}");
}
Console.WriteLine("Serie concluida! descanso concluida");