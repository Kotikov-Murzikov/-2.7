
Console.Write("Введите длину ребра куба: ");
double a;
double e = Convert.ToDouble(Console.ReadLine());
a = Math.Pow(e, 3);

double b;
b = 4 * Math.Pow(e, 2);

Console.WriteLine($"При длине ребра в {e}, объём куба равен {a}, а площадь боковой поверхности куба равна {b}");