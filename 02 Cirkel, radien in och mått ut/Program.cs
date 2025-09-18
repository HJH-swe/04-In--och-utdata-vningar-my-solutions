//2.Skriv ett program som läser radien r för en cirkel och skriver ut dess
//  omkrets och area

Console.Write("Skriv in cirkelns radie: ");
double radie = double.Parse(Console.ReadLine());
Console.WriteLine("Cirkelns omkrets är {0:0.00} och arean är {1:0.00}", (2 * radie * Math.PI), (Math.PI * (radie * radie)));
Console.ReadLine();