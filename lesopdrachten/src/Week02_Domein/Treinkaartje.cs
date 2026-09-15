namespace Week02_Domein;

public class Treinkaartje
{
    public double Afstand { get; }
    public int Leeftijd { get; }
    public decimal PrijsPerKm { get; }

    public Treinkaartje(double afstand, int leeftijd, decimal prijsPerKm = 0.20m)
    {
        if (afstand <= 0)
            throw new ArgumentOutOfRangeException(nameof(afstand));

        if (leeftijd < 0 || leeftijd > 125)
            throw new ArgumentOutOfRangeException(nameof(leeftijd));

        if (prijsPerKm <= 0)
            throw new ArgumentOutOfRangeException(nameof(prijsPerKm));

        Afstand = afstand;
        Leeftijd = leeftijd;
        PrijsPerKm = prijsPerKm;
    }

    public decimal Korting => Leeftijd switch
    {
        <= 11 => 0.50m,
        >= 65 => 0.30m,
        _ => 0m
    };

    public decimal Basisprijs => Math.Round((decimal)Afstand * PrijsPerKm, 2);

    public decimal BerekenPrijs()
    {
        return Math.Round(Basisprijs * (1m - Korting), 2);
    }
}
