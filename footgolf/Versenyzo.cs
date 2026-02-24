class Versenyzo
{
    public string nev { get; set; }
    public string kategoria { get; set; }
    public string egyesulet { get; set; }
    public int pontszam1 { get; set; }
    public int pontszam2 { get; set; }
    public int pontszam3 { get; set; }

    public int pontszam4 { get; set; }
    public int pontszam5 { get; set; }
    public int pontszam6 { get; set; }
    public int pontszam7 { get; set; }
    public int pontszam8 { get; set; } 

    public Versenyzo(string sor)
    {
        string[]  darabok = sor.Split(';');
        nev = darabok[0];
        kategoria = darabok[1];
        egyesulet = darabok[2];
        pontszam1 = int.Parse(darabok[3]);
        pontszam2 = int.Parse(darabok[4]);
        pontszam3 = int.Parse(darabok[5]);
        pontszam4 = int.Parse(darabok[6]);
        pontszam5 = int.Parse(darabok[7]);
        pontszam6 = int.Parse(darabok[8]);
        pontszam7 = int.Parse(darabok[9]);
        pontszam8 = int.Parse(darabok[10]);
    }


    public int OsszPontszam()
    {
        var pontok = new[]
        {
        pontszam1, pontszam2, pontszam3, pontszam4,
        pontszam5, pontszam6, pontszam7, pontszam8};
        var legrosszabbKetto = pontok
            .OrderBy(p => p)
            .Take(2)
            .ToList();

        int osszeg = pontok.Sum() - legrosszabbKetto.Sum();
        int bonusz = legrosszabbKetto
            .Count(p => p != 0) * 10;

        return osszeg + bonusz;
    }

    public override string ToString()
        => $"Név: {nev}\n" + $"Egyesület: {egyesulet}\n" + $"Összpontszám:  {OsszPontszam()}";
}

