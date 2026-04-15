//Semaforo Simples

Console.Write("Qual a cor do semafaro? (Verde/Amarelo/Vermelho)");
String cor = Console.ReadLine();

if (cor =="Verde")
{
    Console.WriteLine("Siga em frente");
}
else if (cor =="Amarelo")
{
    Console.WriteLine("Atencao Reduza a velocidade");
}
else if (cor =="Vermelho")
{
    Console.WriteLine("Pare Aguarde o sinal verde");
}
else
{
    Console.WriteLine("erro Cor invalida");
}