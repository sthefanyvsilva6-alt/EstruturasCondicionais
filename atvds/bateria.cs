int hora = 0;
double consumoPorHora = 5;

Console.WriteLine("Digite a carga inicial de bateria (0 a 100)");
double bateria = double.Parse (Console.ReadLine());

while (bateria > 0)
{
hora = hora + 1;
bateria =  bateria - consumoPorHora;
if (bateria <-0)
{
    bateria = 0;
}
Console.WriteLine($"Hora: {hora} -Carga: {bateria}%");
if (bateria <=20 && bateria >0)  
{
    Console.WriteLine(">> Alerta Carga Baixa! Modo economia ativado");
}
}
Console.WriteLine("STATUS: Bateria 0%. Disositivo desligado");

