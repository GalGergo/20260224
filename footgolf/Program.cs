using System.Text;
const string SrcPath = "..\\..\\..\\data\\fob2016.txt";

List<Versenyzo> versenyzok = [];

using StreamReader sr = new(SrcPath, Encoding.UTF8);

while (!sr.EndOfStream)
{
    versenyzok.Add(new Versenyzo(sr.ReadLine()!));
}
//3.feladat
Console.WriteLine($"3.feladat: versenyzők száma: {versenyzok.Count}");

// 4. feladat
double arany = versenyzok.Count(v => v.kategoria == "Noi")
               * 100.0 / versenyzok.Count;
Console.WriteLine($"{arany:0.00}");

//6.feladat
var noiBajnok = versenyzok
    .Where(v => v.kategoria == "Noi")
    .MaxBy(v => v.OsszPontszam());

Console.WriteLine("6.feladat" + noiBajnok);

// 7.feladat
Console.WriteLine("7. feladat");
using StreamWriter sw = new("osszpontFF.txt", false, Encoding.UTF8);
foreach (var v in versenyzok.Where(v => v.kategoria == "Felnott ferfi"))
{
    sw.WriteLine($"{v.nev};{v.OsszPontszam()}");
}
Console.WriteLine("osszpontFF.txt fájl elkészült.");

// 8.feladat
Console.WriteLine("8.feladat");
var egyesuletStat = new Dictionary<string, int>();
foreach (var v in versenyzok)
{
    var e = v.egyesulet.Trim();
    if (!e.Equals("n.a.") && !e.Equals("n.a"))
    {
        if (egyesuletStat.ContainsKey(e)) egyesuletStat[e]++;
        else egyesuletStat[e] = 1;
    }
}
foreach (var kvp in egyesuletStat.Where(k => k.Value >= 2).OrderByDescending(k => k.Value))
    Console.WriteLine($"{kvp.Key} - {kvp.Value} fő");