//1. Entradas de dados
Console.Write("Digite a ptimeira nota: ");
double nota1 = double.Parse(Console.ReadLine());

Console.Write("Digite a segunda nota: ");
double nota2 = double.Parse(Console.ReadLine());
// Calculo da media
double media = (nota1 + nota2);

// Estrutura de decisao
if (media >=7)
{
      Console.WriteLine ("Aprovado! Media: " + media);
}
else
{
    Console.WriteLine("Reprovado! Media: " + media);
}