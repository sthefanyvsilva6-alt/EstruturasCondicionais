Console.Write("Nome do funcionario: ");
string funcionario = Console.ReadLine();

Console.Write("valor da hora: ");
double valorHora = double.Parse(Console.ReadLine());
Console.Write("Horas trabalhadas: ");
double horas = double.Parse(Console.ReadLine());

double salarioTotal = valorHora * horas;

Console.WriteLine("o funcionario " + funcionario + " deve receber R$ " + salarioTotal);