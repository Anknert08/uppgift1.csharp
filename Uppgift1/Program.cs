// See https://aka.ms/new-console-template for more information
//Koden visar inte Å, Ä eller Ö i terminalen
Console.OutputEncoding = System.Text.Encoding.UTF8;



Console.WriteLine("Skriv ett tal: ");
int tal = int.Parse(Console.ReadLine());
Console.WriteLine("du skrev: " + tal);

Console.WriteLine("Skriv ett till tal: ");
int tal2 = int.Parse(Console.ReadLine());
Console.WriteLine("du skrev: " + tal2);
Console.WriteLine(tal + tal2);
Console.WriteLine(tal - tal2);

string Name;
Console.WriteLine("Enter your name: ");
Name = Console.ReadLine();
string Surname;
Console.WriteLine("Enter your surname: ");
Surname = Console.ReadLine();
Console.WriteLine(Name + " " + Surname);