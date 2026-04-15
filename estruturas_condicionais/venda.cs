double valortotal;
double valor;
double pagamento;

Console.WriteLine("Qual o valor da compra? ");
valor = double.Parse(Console.ReadLine());

Console.WriteLine("Qual a forma de pagamento? ");

Console.WriteLine(" 1- a vista 2- cartao 3-parcelado");
pagamento = double.Parse(Console.ReadLine());

switch (pagamento)
{
    case 1:
    valortotal = valor * 0.90;
    Console.WriteLine($"Valor a pagar: {valortotal }");
    break;

    case 2:
    valortotal = valor;
    Console.WriteLine($"VAlor a pagar: {valortotal} ");
    break;

    case 3:
    valortotal = valor + 1.05;
    Console.WriteLine($"Valor a pagar: {valortotal} ");
    break;

    default:
    Console.WriteLine("valor errado!!");
    break;
}