namespace Week02_Domein;

public class Werkweek
{
    public decimal Uren { get; }
    public decimal Uurloon { get; }

    public Werkweek(decimal uren, decimal uurloon)
    {
        if (uren < 0 || uren > 168)
            throw new ArgumentOutOfRangeException(nameof(uren));

        if (uurloon < 0)
            throw new ArgumentOutOfRangeException(nameof(uurloon));

        Uren = uren;
        Uurloon = uurloon;
    }

    public decimal NormaleUren => Math.Min(Uren, 40m);
    public decimal Overuren => Math.Max(0m, Uren - 40m);

    public decimal BerekenBrutoloon()
    {
        return (NormaleUren * Uurloon) + (Overuren * Uurloon * 1.5m);
    }
}
