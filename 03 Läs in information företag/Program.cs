//3.Ett företag har namn, adress, telefonnummer, faxnummer, hemsida och
//  chef. Chefen har förnamn, efternamn, e-postadress och
//  telefonnummer. Skriv ett program som läser informationen om
//  företaget och chefen och skriver dem till konsolen

using System.Xml;

Företag företag = new Företag();
Chef chef = new Chef();

Console.WriteLine("Ange följande information om företaget");
Console.Write("\nNamn: ");
företag.namn = Console.ReadLine();
Console.Write("\nAdress: ");
företag.adress = Console.ReadLine();
Console.Write("\nTelefonnummer: ");
företag.telefonnummer = Console.ReadLine();
Console.Write("\nFaxnummer: ");
företag.faxnummer = Console.ReadLine();
Console.Write("\nHemsida: ");
företag.hemsida = Console.ReadLine();
Console.Write("\nChef: ");
företag.chef = Console.ReadLine();

Console.Clear();

Console.WriteLine("Ange följande information om chefen {0} ", företag.chef);
Console.Write("\nFörnamn: ");
chef.förnamn = Console.ReadLine();
Console.Write("\nEfternamn: ");
chef.efternamn = Console.ReadLine();
Console.Write("\nE-postadress: ");
chef.epost = Console.ReadLine();
Console.Write("\nTelefonnummer: ");
chef.telefonnummer = Console.ReadLine();

Console.Clear();

Console.WriteLine("Följande information har sparats");
Console.WriteLine("\nFöretaget: {0}, {1}, {2}, {3}, {4}, {5} ", 
    företag.namn, företag.adress, företag.telefonnummer, företag.faxnummer, företag.hemsida, företag.chef);
Console.WriteLine("\nChefen: {0}, {1}, {2}, {3}", 
    chef.förnamn, chef.efternamn, chef.epost, chef.telefonnummer);


Console.Read();
internal struct Företag 
{
    internal string namn;
    internal string adress;
    internal string telefonnummer;
    internal string faxnummer;
    internal string hemsida;
    internal string chef;
}

internal struct Chef
{
    internal string förnamn;
    internal string efternamn;
    internal string epost;
    internal string telefonnummer;
}