using Week02_Domein;
using Xunit;

namespace Week02_Domein.Tests;

public class TreinkaartjeTests
{
    private const double Afstand = 50.0;

    [Theory]
    [InlineData(0, 0.50, 5.00)]
    [InlineData(5, 0.50, 5.00)]
    [InlineData(11, 0.50, 5.00)]
    [InlineData(12, 0.00, 10.00)]
    [InlineData(30, 0.00, 10.00)]
    [InlineData(64, 0.00, 10.00)]
    [InlineData(65, 0.30, 7.00)]
    [InlineData(70, 0.30, 7.00)]
    [InlineData(100, 0.30, 7.00)]
    public void BerekenPrijs_Leeftijdsgrenzen_GeeftJuisteKortingEnPrijs(int leeftijd, decimal verwachteKorting, decimal verwachtePrijs)
    {
        var kaartje = new Treinkaartje(Afstand, leeftijd);

        Assert.Equal(verwachteKorting, kaartje.Korting);
        Assert.Equal(verwachtePrijs, kaartje.BerekenPrijs());
    }

    [Fact]
    public void BerekenPrijs_AfwijkendTarief_Klopt()
    {
        var kaartje = new Treinkaartje(100.0, 65, 0.35m);

        Assert.Equal(24.50m, kaartje.BerekenPrijs());
    }

    [Theory]
    [InlineData(-1)]
    [InlineData(126)]
    public void Constructor_OngeldigeLeeftijd_GooitException(int leeftijd)
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => new Treinkaartje(Afstand, leeftijd));
    }

    [Theory]
    [InlineData(0.0)]
    [InlineData(-5.0)]
    public void Constructor_OngeldigeAfstand_GooitException(double ongeldigeAfstand)
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => new Treinkaartje(ongeldigeAfstand, 25));
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-0.10)]
    public void Constructor_OngeldigePrijsPerKm_GooitException(decimal prijs)
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => new Treinkaartje(50.0, 25, prijs));
    }
}
