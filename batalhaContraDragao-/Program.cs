int vidaDragao = 100;
int escolha;
int turno;
int danoGerado;

Console.WriteLine("=== DESAFIO DO DRAGAO ===");
Console.WriteLine("Voce tem 5 turnos para derrotar a fera!");

 //inicio do laco for
 for (turno = 1; turno <= 5; turno++)
{
    Console.WriteLine("\n-------------------------");
    Console.WriteLine($"turno {turno} | VIDA DO DRAGAO: {vidaDragao} HP");
    Console.WriteLine("[1] Ataque com espada");
    Console.WriteLine("[2] lanca Magia");
    Console.WriteLine("[3] cura");

    escolha = int.Parse(Console.ReadLine());

if (escolha == 1)
    {
        danoGerado = 20;
        vidaDragao = vidaDragao - danoGerado;
        Console.WriteLine($"voce golpeou o dragao {danoGerado} de dano");
    }
else if (escolha == 2)
    {
        danoGerado = 35;
        vidaDragao = vidaDragao - danoGerado;
        Console.WriteLine($"Magia Poderosa! Causou {danoGerado} de dano");
    }
    else
    {
        Console.WriteLine("Voce se curou, mas o dragao riu de voce!");
    }

    //verifica se o dragao morreu
if (vidaDragao <= 0)
    {
        Console.WriteLine("O dragao morreu!");
        break;
    }
}
if (vidaDragao > 0)
{
    Console.WriteLine("o tempo acabou. O dragao te derrotou!");
}
