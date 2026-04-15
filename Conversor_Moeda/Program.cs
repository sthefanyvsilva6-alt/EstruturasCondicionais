//Conversor de Reais para Centavos

Console.Write("Digite o valor em reais: ");
double reais = double.Parse(Console.ReadLine());

double centavos = reais * 100;

Console.WriteLine("o valor em centavos e: " + centavos);