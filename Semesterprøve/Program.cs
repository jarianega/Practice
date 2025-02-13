using System.Diagnostics;
using System.Runtime.CompilerServices;

public class Vagt
{
    public string Navn { get; }
    public DateTime TidFra { get; }
    public DateTime TidTil { get; }

    internal readonly List<Medarbejder> _medarbejdere = new ();
    public List<Medarbejder?> Medarbejdere
    {
        get
        {
            return new List<Medarbejder?>(_medarbejdere);
        }
    }

    private readonly List<Antal> _antal = new();
    public List<Antal> Antal
    {
        get
        {
            return new List<Antal>(_antal);
        }
    }

    public Vagt(string navn, DateTime tidFra, DateTime tidTil)
    {
        Navn = navn;
        TidFra = tidFra;
        TidTil = tidTil;
    }

    public Antal CreateAntal(int amount, Funktion funktion)
    {
        Antal antal = new Antal(amount, funktion);
        return antal;
    }

    public Medarbejder? FindMedarbejder(TimeOnly tidspunkt, int antalTimer)
    {
        foreach (var medarbejder in Medarbejdere)
        {
            if (medarbejder != null && medarbejder.TypiskMødetid == tidspunkt && medarbejder.AntalTimerPrDag == antalTimer)
            {
                return medarbejder;
            }
        }

        return null;
    }

    public int BeregnTimeForbrug()
    {
        TimeSpan span = TidTil - TidFra;
        double minutter = span.Minutes;
        double timer = Math.Round(minutter * Medarbejdere.Count);
        return (int)timer;
    }

    public int AntalMedarbejdereMedFunktion(Funktion funktion)
    {
        int count = 0;
        
        foreach (var medarbejder in Medarbejdere)
        {
            foreach (var funktion1 in medarbejder.Funktioner)
            {
                if (funktion1 == funktion)
                {
                    count++;
                }
            }
        }

        return count;
    }

    public Medarbejder[] SkalAdviseresOmMødetid()
    {
        Medarbejder[] temp = new Medarbejder[Medarbejdere.Count];

        int i = 0;
        
        foreach (var medarbejder in Medarbejdere)
        {
            if (medarbejder != null && medarbejder.TypiskMødetid.CompareTo(TidFra) > 0)
            {
                temp[i] = medarbejder;
                i++;
            }
        }
        
        Medarbejder[] medarbejdere = new Medarbejder[i];

        int k = 0;
        
        for (int j = 0; j < temp.Length; j++)
        {
            medarbejdere[k] = temp[j];
            k++;
        }

        return medarbejdere;
    }

    public string Status()
    {
        string ressourcer = "Ressourcer tildelt";
        int i = 0;
        while (ressourcer == "Ressourcer tildelt" && i < Antal.Count) {
            if (Mangler(Antal[i].Amount, Antal[i].Funktion)) {
                ressourcer = "Manglende ressourcer";
            }
            else {
                i++;
            }
        }
        return ressourcer;
    }
    
    private bool Mangler(int krævetAntal, Funktion funktion){
        bool mangler = false;
        int j = 0;
        while (!mangler && j < Medarbejdere.Count) {
            if (AntalMedarbejdereMedFunktion(funktion) < krævetAntal) {
                mangler = true;
            }
            else {
                j++;
            }
        }
        return mangler;
    }
}


public class Medarbejder
{
    public string Navn { get; }
    public int AntalTimerPrDag { get; }
    public TimeOnly TypiskMødetid { get; }

    private List<Vagt> _vagter = new();
    public List<Vagt> Vagter
    {
        get
        {
            return new List<Vagt>(_vagter);
        }
    }

    private List<Funktion> _funktioner = new List<Funktion>();
    public IReadOnlyList<Funktion> Funktioner => _funktioner;

    public Medarbejder(string navn, int antalTimerPrDag, TimeOnly typiskMødetid)
    {
        Navn = navn;
        AntalTimerPrDag = antalTimerPrDag;
        TypiskMødetid = typiskMødetid;
    }

    // public void AddVagt(Vagt vagt)
    // {
    //     _vagter.Add(vagt);
    //     vagt._medarbejdere.Add(this);
    // }

    public void AddVagt(Vagt vagt)
    {
        foreach (var vagt1 in Vagter)
        {
            if (vagt1.TidFra < vagt.TidTil && vagt.TidFra < vagt1.TidTil)
            {
                throw new Exception(Navn + "har allerede vagten '" + vagt1.Navn + "' på dette tidspunkt");
            }
            _vagter.Add(vagt);
            vagt._medarbejdere.Add(this);
        }
    }
    
    public void RemoveVagt(Vagt vagt)
    {
        _vagter.Remove(vagt);
        vagt._medarbejdere.Remove(this);
    }

    public void AddFunktion(Funktion funktion)
    {
        _funktioner.Add(funktion);
    }
    
    public void RemoveFunktion(Funktion funktion)
    {
        _funktioner.Remove(funktion);
    }
}


public class Antal
{
    public int Amount { get; }
    public Funktion Funktion { get; }

    internal Antal(int amount, Funktion funktion)
    {
        Amount = amount;
        Funktion = funktion;
    }
}


public class Funktion
{
    public string Navn { get; }
}
