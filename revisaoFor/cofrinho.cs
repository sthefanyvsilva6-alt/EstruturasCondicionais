int saldo = 0;
Console.WriteLine("==MEU COFRINHO");

while (saldo < 500)
{
    Console.WriteLine("saldo atual R$:" + saldo);
    saldo = saldo + 50;

    Console.WriteLine("Depositando saldo novo de R$50,00" + saldo);
}
Console.WriteLine("parabens! voce atingiu a meta.");