// Declaracao de variaveis
int x;
int r;
int cont;

// estrutura de repeticao
for (cont = 1; cont <= 40; cont++)
{
    //Entrada de dados
    x = int.Parse(Console.ReadLine());

    //Processamento
    r = x * 12;

    //Saida de console
    Console.WriteLine(r);
}