using Week02_Domein;
using Xunit;

namespace Week02_Domein.Tests;

public class WerkweekTests
{
    private const decimal Uurloon = 20m;

    [Fact]
    public void BerekenBrutoloon_NulUur_IsNul()
    {
        var week = new Werkweek(0m, Uurloon);

        Assert.Equal(0m, week.BerekenBrutoloon());
        Assert.Equal(0m, week.NormaleUren);
        Assert.Equal(0m, week.Overuren);
    }

    [Fact]
    public void BerekenBrutoloon_39Uur_GeenOverwerk()
    {
        var week = new Werkweek(39m, Uurloon);

        Assert.Equal(780m, week.BerekenBrutoloon());
        Assert.Equal(39m, week.NormaleUren);
        Assert.Equal(0m, week.Overuren);
    }

    [Fact]
    public void BerekenBrutoloon_Precies40Uur_GeenOverwerk()
    {
        var week = new Werkweek(40m, Uurloon);

        Assert.Equal(800m, week.BerekenBrutoloon());
        Assert.Equal(40m, week.NormaleUren);
        Assert.Equal(0m, week.Overuren);
    }

    [Fact]
    public void BerekenBrutoloon_41Uur_EenOverwerkuur()
    {
        var week = new Werkweek(41m, Uurloon);

        Assert.Equal(830m, week.BerekenBrutoloon());
        Assert.Equal(40m, week.NormaleUren);
        Assert.Equal(1m, week.Overuren);
    }

    [Fact]
    public void BerekenBrutoloon_50Uur_TienOverwerkuren()
    {
        var week = new Werkweek(50m, Uurloon);

        Assert.Equal(1100m, week.BerekenBrutoloon());
        Assert.Equal(40m, week.NormaleUren);
        Assert.Equal(10m, week.Overuren);
    }

    [Fact]
    public void BerekenBrutoloon_GebrokenUren_Klopt()
    {
        var week = new Werkweek(40.5m, Uurloon);

        Assert.Equal(815m, week.BerekenBrutoloon());
        Assert.Equal(0.5m, week.Overuren);
    }

    [Theory]
    [InlineData(-1)]
    [InlineData(-0.01)]
    [InlineData(168.1)]
    public void Constructor_OngeldigeUren_GooitException(decimal uren)
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => new Werkweek(uren, Uurloon));
    }

    [Fact]
    public void Constructor_NegatiefUurloon_GooitException()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => new Werkweek(40m, -0.01m));
    }
}
