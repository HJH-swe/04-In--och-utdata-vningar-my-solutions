//8. Skriv ett program som läser in ett heltal n och skriver ut alla heltal i
//  intervallet [1..n], vart och ett på en egen rad8. Skriv ett program som läser in ett heltal n och skriver ut alla heltal i
//  intervallet [1..n], vart och ett på en egen rad

Console.Write("Skriv in ett heltal (större än 1): ");
int n = int.Parse(Console.ReadLine());

for  (int i = 1; i <= n; i++)
{
    Console.Write("{0} - ", i);
}