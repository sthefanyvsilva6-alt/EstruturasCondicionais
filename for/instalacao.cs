int porcentagem;
int cont;

Console.WriteLine("Iniciando a Instalacao...");
// O laco vai de um  1 a 10
for (cont = 1; cont <=10; cont++)
{
    porcentagem = cont * 10;
    Console.WriteLine($"Progresso {porcentagem}%");
}
Console.WriteLine("\n Sistema instalado com sucesso"); 