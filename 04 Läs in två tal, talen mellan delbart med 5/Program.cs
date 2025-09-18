//4.Skriv ett program som läser två positiva heltal och skriver hur många
//  tal p som finns mellan dem som är jämnt delbara med 5. exempel:
//  p(17, 25) = 2

Console.WriteLine("Skriv in två heltal (mellan 1 och 100)");
Console.Write("Tal a: ");
int a = int.Parse(Console.ReadLine());
Console.Write("Tal b: ");
int b = int.Parse(Console.ReadLine());

int p = (a > b) ? (a - b) : (b - a);
//Console.WriteLine(p); - kollade att p blev rätt
int result;

if (p % 5 == 0 && p != 0)
{
    result = p / 5 - 1;
}
else
{
    result = p / 5;
}

Console.WriteLine($"Talen {a} och {b} har {result} tal mellan sig som är jämnt delbara med 5.");
