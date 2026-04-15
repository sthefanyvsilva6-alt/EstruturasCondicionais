int vidaDragao;
int dano;
int escolha;
int turno; inteiro;

Console.Write("Um dragao apareceu!voce tem 5 turnos ara derrota-lo");


Console.Write("Escolha: 1-Espada, 2-Magia, 3-curar");

if (escolha ==1)

{
dano = 20;
vidaDragao == vidaDragao - dano;
}

{
Console.Write("Golpe certeiro! -20H");
}

if (escolha == 2)
{
    dano = 35;
    vidaDragao == vidaDragao - dano;
}

Console.Write("Explosao magica! -35 HP");
{
    Console.Write("Voce se curou, mas o dragao riu de voce.");
}

if (vidaDragao <= 0)

{
    Console("VOCE VENCEU");
}

if (vidaDragao >0)
{
Console.Write("O tempo acabou. O dragao te derrotou! ");
}