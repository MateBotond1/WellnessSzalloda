using WellnessSzalloda;
List<Foglalas> Adatok=new List<Foglalas>();
Console.WriteLine("Adatok beolvasása a foglalasok.txt fájlból...");
Console.WriteLine("\nRögzített szállodai foglalások:");
foreach(string sor in File.ReadAllLines("foglalasok.txt").Skip(1))
{
    Adatok.Add(new Foglalas(sor));
}
foreach(Foglalas aktualis in Adatok)
{
    Console.WriteLine(aktualis);
}
Foglalas legjobb = Adatok.MaxBy(x => x.FizetendoOsszeg());
Console.WriteLine("\nÖsszesített statisztika:");
Console.WriteLine($"Szálloda teljes bevétele: {Adatok.Sum(x => x.FizetendoOsszeg())} Ft");
Console.WriteLine($"Legrövidebb tartózkodás: {Adatok.Min(x=>x.EjszakakSzama)} éjszaka, leghosszabb tartózkodás: {Adatok.Max(x=>x.EjszakakSzama)} éjszaka");
Console.WriteLine($"Átlagos tartózkodási idő: {(Adatok.Average(x=>x.EjszakakSzama)):F1} éjszaka");
Console.WriteLine($"Legtöbbet fizető vendég: {legjobb.VendegNev} ({legjobb.FizetendoOsszeg()} Ft)");
int wellnesses = Adatok.Count(x => x.WellnessCsomag == true);
Console.WriteLine($"Wellness csomagos foglalások száma: {wellnesses} db");
List<Foglalas> lakosztalyok = Adatok.Where(x => x.SzobaTipus == "LAKOSZTALY").ToList();
Console.WriteLine("\nLAKOSZTALY foglalások:");
foreach(var sor in lakosztalyok)
{
    Console.WriteLine($"{sor.VendegNev} ({sor.EjszakakSzama} éjszaka)");
}
Console.WriteLine("\nEldöntés:");
bool eldontes = Adatok.Any(x => x.FizetendoOsszeg() > 200000);
if (eldontes = true) { Console.WriteLine($"Volt 200 000 Ft feletti foglalás: Igen"); }
else { Console.WriteLine("Volt 200 000 Ft feletti foglalás: Nem"); }