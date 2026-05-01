using OOP_Rud;

public class Õpetaja : Isik, ITööline 
{
    public string Aine { get; set; }
    public int Tunnitasu { get; set; }
    public int Tunnidkuus { get; set; }
    public TööTüüp VäljamakseTüüp { get; set; }

    public Õpetaja() : base("Tundmatu")
    {
    }

    public Õpetaja(string nimi, int sunniaasta) : base(nimi)
    {
        Sunniaasta = sunniaasta;


    }

    // Harjutus 5: konstruktor nime, aine ja tunnitasuga
    public Õpetaja(string nimi, string aine, int tunnitasu) : base(nimi)
    {
        Aine = aine;
        Tunnitasu = tunnitasu;
    }


    public void Õpeta()
    {
        Console.WriteLine($"{Nimi} õpetab ainet: {Aine}.");
    }

    public double ArvutaPalk()
    {
        return Tunnitasu * Tunnidkuus;
    }

    public override void Kirjelda()
    {
        Console.WriteLine($"Mina olen õpetaja {Nimi} ja õpetan {Aine}.");
    }
}

