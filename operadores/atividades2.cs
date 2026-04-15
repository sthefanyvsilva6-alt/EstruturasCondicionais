int x = 4;
int x1 = 9;
int x2 = 5;
bool xre;

xre = (((2 + 5)* 3) + x + 5) < x1;
Console.WriteLine(xre);

xre = ((((2 + 5) * 3) + (x + 5)) < x1) == (x == 6 + x2 * 2);
Console.WriteLine(xre);

xre = (((3 * 6) + x - 3) < x2);
Console.WriteLine(xre);

xre = ((7 * 8) > (x+ 4)) && (x + 4 > x1) && (x != 2 + x2 * 9);
Console.WriteLine(xre);