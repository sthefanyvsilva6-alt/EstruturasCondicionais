Console.Write("Digite o preco do produto: ");
double preco = double.Parse(Console.ReadLine());
bool caro = (preco > 50.0);
Console.WriteLine("O produto custa mais de R$50.00 " + caro);