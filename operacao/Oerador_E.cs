Console.Write("Digite um numero: ");
int num = int.Parse(Console.ReadLine());
bool resultado = (num > 10) && (num<20);
Console.WriteLine("O numero esta entre 10 e 20? " + resultado);