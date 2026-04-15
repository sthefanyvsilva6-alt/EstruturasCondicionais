Console.Write("Digite sua nota");
int nota = int.Parse(Console.ReadLine());
bool foiaprovado =(nota > 10) || (nota < 6);
Console.WriteLine("a nota foi maior ou igual a 6 " +foiaprovado);