#nullable disable
const string FilePath = "data\\videogames.csv";
List<Videogame> games = [];
using StreamReader sr = new(FilePath);
_ = sr.ReadLine();
while (!sr.EndOfStream)
{
    var line = sr.ReadLine();
    if (string.IsNullOrWhiteSpace(line)) continue;
    var t = line.Split(',');
    games.Add(new()
    {
        Cim = t[0],
        Mufaj = t[1],
        KiadasDatum = DateTime.Parse(t[2]),
        AktivJatekosok = int.Parse(t[3]),
        Ertekeles = float.Parse(t[4].Replace('.', ','))
    });
}
var f1 = games.Count(g => g.Ertekeles > 4.5f);
Console.WriteLine($"1. feladat: {f1} db");
var f2 = games.MaxBy(g => g.AktivJatekosok);
Console.WriteLine($"2. feladat:\n{f2}");
var f3 = games.Any(g => g.KiadasDatum < new DateTime(2020, 1, 1));
Console.WriteLine($"3. feladat: {(f3 ? "Van" : "Nincs")}");
var f4 = games.Average(g => g.Ertekeles);
Console.WriteLine($"4. feladat: {f4:0.00}");
var f5 = games.SingleOrDefault(g => g.Cim == "Cyber City 2077");
Console.WriteLine($"5. feladat:\n{(f5 is null ? "\tnincs találat" : f5)}");
var f6 = games
   .Where(g => g.Mufaj == "RPG")
   .OrderByDescending(g => g.KiadasDatum);
Console.WriteLine("6. feladat:");
foreach (var g in f6)
{
    Console.WriteLine($"{g}\n\t");
}
var f7 = games
   .OrderByDescending(g => g.Ertekeles)
   .Take(3);
Console.WriteLine("7. feladat:");
foreach (var g in f7)
{
    Console.WriteLine($"{g}\n\t");
}
var f8 = games
   .Where(g => g.KiadasDatum.Year >= 2022)
   .Average(g => g.AktivJatekosok);
Console.WriteLine($"8. feladat: {f8:0.00} fő");
var f9 = games.GroupBy(g => g.Mufaj);
Console.WriteLine("9. feladat:");
foreach (var group in f9)
{
    Console.WriteLine($"\t{group.Key}: {group.Count()} db");
}
var f10 = games.GroupBy(g => g.Mufaj);
Console.WriteLine("10. feladat:");
foreach (var group in f10)
{
    var best = group.MaxBy(g => g.Ertekeles);
    Console.WriteLine($"\t[{group.Key}] -> {best.Cim} ({best.Ertekeles:0.0})");
}
Console.ReadKey();