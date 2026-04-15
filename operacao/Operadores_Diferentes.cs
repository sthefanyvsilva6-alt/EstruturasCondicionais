using System.Runtime.CompilerServices;

Console.Write("perfil(professor ou aluno): ");
string perfil = Console.ReadLine();

Console.Write("Esta no horario de aula de aula? (true/false): ");
bool estaNoHorario = bool.Parse(Console.ReadLine());

if (perfil == "professor") || 