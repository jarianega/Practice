namespace L23ex1;

public enum Race
{
    Puddel,
    Bokser,
    Terrier
}

public class Hund
{
    public string Navn { get; set; }
    public bool Stamtavle { get; set; }
    public int Pris { get; set; }
    public Race Race { get; set; }

    public Hund(string navn, bool stamtavle, int pris, Race race)
    {
        Navn = navn;
        Stamtavle = stamtavle;
        Pris = pris;
        Race = race;
    }
}

public class Test
{
    public static int SamletPris(List<Hund> hunde, Race race)
    {
        int pris = 0;
        
        for (int i = 0; i < hunde.Count; i++)
        {
            if (hunde[i].Race == race)
            {
                pris += hunde[i].Pris;
            }
        }

        return pris;
    }

    public static void Main()
    {
        Hund fido = new ("Fido",true,2000,Race.Bokser);
        Hund pølse = new ("Pølse",false,200,Race.Terrier);
        Hund berta = new ("Berta",true,4000,Race.Puddel);
        Hund plet = new ("Plet",false,1000,Race.Puddel);
        Hund hannibal = new ("Hannibal",true,500,Race.Bokser);

        List<Hund> hunde = new ()
        {
            fido,
            pølse,
            berta,
            plet,
            hannibal
        };

        Console.WriteLine(Test.SamletPris(hunde,Race.Puddel));
    }
}