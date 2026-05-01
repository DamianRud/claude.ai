using OOP_Rud;

public class Direktor : Õpetaja2
{
    public double Bonus { get; set; }

    public Direktor(string nimi, double palk, double bonus)
        : base(nimi, palk)
    {
        Bonus = bonus;
    }

    public override double CalculatorPalk()
    {
        return base.CalculatorPalk() + Bonus;
    }
}