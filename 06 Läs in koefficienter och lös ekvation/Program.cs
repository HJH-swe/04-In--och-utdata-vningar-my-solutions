//6.Skriv ett program som läser in koefficienterna a, b och c för en
//  andragradsekvation ax2+bx+c=0 och löser den (dvs skriver ut dess
//  reella rötter)

Console.WriteLine("Skriv in koefficienterna för en andragradsekvation");
Console.Write("\ta = ");
double a = double.Parse(Console.ReadLine());
Console.Write("\tb = ");
double b = double.Parse(Console.ReadLine());
Console.Write("\tc = ");
double c = double.Parse(Console.ReadLine());

//Lösningar för x, det finns två, + eller - roten
//Först skapar jag en variabel för delen av ekvationen som är återkommande, blir lättare att skriva ekvationen då
double bDiv2a = b / (2 * a);

double firstSolution = -bDiv2a + Math.Sqrt((bDiv2a * bDiv2a) - (c / a));
double secondSolution = -bDiv2a - Math.Sqrt((bDiv2a * bDiv2a) - (c / a));

Console.WriteLine("De reella rötterna är {0} eller {1}", firstSolution, secondSolution);