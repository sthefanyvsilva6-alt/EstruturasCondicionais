//Um cinema da desconto para quem tem menos de 12 anos OU]
//mais de 60 anos. Peca a idade e verifique se ela tem direito ao desconto.
Console.Write("Digite sua idade: ");
int idade = int.Parse(Console.ReadLine());
bool temDesconto = (idade < 12) || (idade>60);
Console.WriteLine("Tem direito ao desconto? " +temDesconto);