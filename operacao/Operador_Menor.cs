Console.Write("Quantidade de aluno: ");
int qtd = int.Parse(Console.ReadLine());
bool salaPequena = (qtd < 20);
Console.WriteLine("A sala tem menos de 20 alunos?" + salaPequena);