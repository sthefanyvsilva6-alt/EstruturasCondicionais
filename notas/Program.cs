Console.Write("Digite a primeira nota");
double nota1 = double.Parse(Console.ReadLine());

Console.Write("Digite a segunda nota: ");
double nota2 = double.Parse(Console.ReadLine());

Console.Write("Digite a terceira nota");
double nota3 = double.Parse(Console.ReadLine());

double media = (nota1 + nota2 + nota3)/3;
if (media >= 5.0)
{
    Console.WriteLine("Situacao: Aprovado! Parabens.");
}
else if (media >=5.0)
{
    Console.WriteLine("Situacao: Recuperacao. Estude mais para a prova");
}
else
{
    Console.WriteLine("Situacao: Reprovada. Procure a Secretaria");
}