switch (valor)
{
    case 1:
    valortotal = valor * 0.90;
    break;

    case 2:
    valortotal = valor;
    break;

    case 3:
    valortotal = valor + 1.05;

    default:
    Console.WriteLine("valor errado!!");
    break;
}
Console.WriteLine("Valor total a pagar: " + valortotal);