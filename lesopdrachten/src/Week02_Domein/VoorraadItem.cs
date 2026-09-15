namespace Week02_Domein;

public class VoorraadItem
{
    public string Code { get; }
    public string Omschrijving { get; }
    public int Voorraad { get; private set; }
    public int Herbestelpunt { get; private set; }

    public VoorraadItem(string code, string omschrijving, int voorraad, int herbestelpunt)
    {
        if (string.IsNullOrWhiteSpace(code))
            throw new ArgumentException("Code mag niet leeg zijn.", nameof(code));

        if (voorraad < 0)
            throw new ArgumentOutOfRangeException(nameof(voorraad));

        if (herbestelpunt < 0)
            throw new ArgumentOutOfRangeException(nameof(herbestelpunt));

        Code = code;
        Omschrijving = omschrijving;
        Voorraad = voorraad;
        Herbestelpunt = herbestelpunt;
    }

    public bool MoetBesteldWorden => Voorraad <= Herbestelpunt;

    public void GeefUit(int aantal)
    {
        if (aantal <= 0)
            throw new ArgumentOutOfRangeException(nameof(aantal));

        if (aantal > Voorraad)
            throw new InvalidOperationException("Onvoldoende voorraad, mag niet negatief worden.");

        Voorraad -= aantal;
    }

    public void VoegToe(int aantal)
    {
        if (aantal <= 0)
            throw new ArgumentOutOfRangeException(nameof(aantal));

        Voorraad += aantal;
    }
}
