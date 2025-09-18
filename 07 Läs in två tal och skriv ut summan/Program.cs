//7.Skriv ett program som läser in ett tal n. Sedan läser det in yttrligare n
//  tal och beräknar och skriver deras summa.

Console.Write("Skriv in två tal \n\na = ");
double a = double.Parse(Console.ReadLine());
Console.Write("b = ");
double b = double.Parse(Console.ReadLine());

Console.WriteLine($"Räkna ut summan: {a} + {b} = {a + b}");