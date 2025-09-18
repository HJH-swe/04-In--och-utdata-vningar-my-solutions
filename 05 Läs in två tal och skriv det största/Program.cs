//5.Skriv ett program som läser två tal från konsolen och skriver det största
//  av dem. Gör det utan att använda en if-sats

Console.Write("Skriv in två tal. Tal a: ");
double a = double.Parse(Console.ReadLine());
Console.Write("Tal b: ");
double b = double.Parse(Console.ReadLine());

Console.WriteLine("Talet {0} är störst", a > b ? a : b);
