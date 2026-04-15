string senha;

Console.WriteLine("Digite a senha");
senha = Console.ReadLine();

while (senha != "Senai123")
{
    Console.WriteLine("Acesso negado");
    senha = Console.ReadLine();
}
Console.WriteLine("Acesso concedido"); 