// 1. Comecamos com o som ligado
bool somligado = true;

// 2. Usamos o ! para dizer que o novo estado e o CONTRARIO do atual
bool mudo = !somligado;

Console.WriteLine("O som esta ligado? " + somligado); // true
Console.WriteLine("O botao Mute esta ativo?" +mudo); // False