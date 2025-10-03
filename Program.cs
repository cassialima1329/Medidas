Console.WriteLine("...Medidas...");
double m, cm, km;
Console.Write("Escreva uma medida (em metros): ");
m = Convert.ToDouble(Console.ReadLine());

cm = m * 100;
km = m / 1000;

Console.WriteLine("----Equivalente----");
Console.WriteLine($"{cm} cm");
Console.WriteLine($"{m} m");
Console.WriteLine($"{km} km");

