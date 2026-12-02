using WellnessSzalloda;
List<Foglalas> Adatok=new List<Foglalas>();
foreach(string sor in File.ReadAllLines("foglalasok.txt").Skip(1))
{
    Adatok.Add(new Foglalas(sor));
}
