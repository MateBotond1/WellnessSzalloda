using WellnessSzalloda;
List<Foglalas> Adatok=new List<Foglalas>();
Console.WriteLine("Adatok beolvasása a foglalasok.txt fájlból...");
foreach(string sor in File.ReadAllLines("foglalasok.txt").Skip(1))
{
    Adatok.Add(new Foglalas(sor));
}
foreach(Foglalas aktualis in Adatok)
{
    Console.WriteLine(aktualis);
}
Foglalas legjobb = Adatok.MaxBy(x => x.FizetendoOsszeg());
Console.WriteLine("Összesített statisztika:");
Console.WriteLine($"Szálloda teljes bevétele: {Adatok.Sum(x => x.FizetendoOsszeg())} Ft");
Console.WriteLine($"Legrövidebb tartózkodás: {Adatok.Min(x=>x.EjszakakSzama)} éjszaka, leghosszabb tartózkodás: {Adatok.Max(x=>x.EjszakakSzama)} éjszaka");
Console.WriteLine($"Átlagos tartózkodási idő: {(Adatok.Average(x=>x.EjszakakSzama)):F1} éjszaka");
Console.WriteLine($"Legtöbbet fizető vendég: {legjobb.VendegNev} ({legjobb.FizetendoOsszeg()} Ft)");

