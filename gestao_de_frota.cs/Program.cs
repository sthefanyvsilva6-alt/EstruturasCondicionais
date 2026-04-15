double trecho;
double consumoM;
double acumuloM =0;

Console.WriteLine("Quantos trechos foram percorridas nesta viagem?");
trecho = double.Parse(Console.ReadLine);

for (double i = 1; i<=trecho; i++)
{
    Console.WriteLine($"Digite o consumo do trecho{i:} ");
    consumoM =  
    double.Parse(Console.ReadLine());

    if ( consumoM <8)
    {
        Console.Write("Desempenho critico: verificar manutencao do veiculo");
    }
else if (consumoM <12)
    {
        Console.Write("Desempenho regular: dentro da media operacional;");
    }
else
    {
        Console.Write("Desempenho economico: motorista eficiente");
    }
acumuloM += consumoM;
}
double media = acumuloM / trecho; 
Console.WriteLine($"media geral de consumo de viagem: {media}");

