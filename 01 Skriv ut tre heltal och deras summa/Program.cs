//1.Skriv ett program som läser tre heltal från konsolen och skriver ut
//  deras summa

Console.WriteLine("Skriv in tre tal: ");
Console.Write("\t a: ");
int a = int.Parse(Console.ReadLine());
Console.Write("\t b: ");
int b = int.Parse(Console.ReadLine());
Console.Write("\t c: ");
int c = int.Parse(Console.ReadLine());

Console.WriteLine($"Summan av {a} + {b} + {c} är {a+b+c}");
Console.ReadLine();