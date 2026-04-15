using System.Diagnostics;

Console.Write("Solicitacao de um numero inteiro: ");
int numero = int.Parse(Console.ReadLine());

int antecessor = numero -1;
int sucessor = numero +1;
Console.WriteLine($"o antecessor e {antecessor} e o sucessor e {sucessor}");