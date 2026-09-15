using Week02_Domein;
using Xunit;

namespace Week02_Domein.Tests;

public class VoorraadItemTests
{
    [Fact]
    public void MoetBesteldWorden_BovenHerbestelpunt_IsFalse()
    {
        var item = new VoorraadItem("ART-001", "Muis", 15, 10);

        Assert.False(item.MoetBesteldWorden);
        Assert.Equal(15, item.Voorraad);
    }

    [Fact]
    public void MoetBesteldWorden_GelijkAanHerbestelpunt_IsTrue()
    {
        var item = new VoorraadItem("ART-002", "Toetsenbord", 10, 10);

        Assert.True(item.MoetBesteldWorden);
    }

    [Fact]
    public void MoetBesteldWorden_OnderHerbestelpunt_IsTrue()
    {
        var item = new VoorraadItem("ART-003", "Kabel", 5, 10);

        Assert.True(item.MoetBesteldWorden);
    }

    [Fact]
    public void GeefUit_GeldigAantal_VerlaagtVoorraad()
    {
        var item = new VoorraadItem("ART-004", "Hub", 20, 5);

        item.GeefUit(8);

        Assert.Equal(12, item.Voorraad);
    }

    [Fact]
    public void GeefUit_TotOnderHerbestelpunt_ActiveertBestellen()
    {
        var item = new VoorraadItem("ART-005", "Standaard", 10, 5);

        item.GeefUit(6);

        Assert.Equal(4, item.Voorraad);
        Assert.True(item.MoetBesteldWorden);
    }

    [Fact]
    public void GeefUit_PreciesTotNul_Klopt()
    {
        var item = new VoorraadItem("ART-006", "Webcam", 5, 2);

        item.GeefUit(5);

        Assert.Equal(0, item.Voorraad);
        Assert.True(item.MoetBesteldWorden);
    }

    [Fact]
    public void GeefUit_MeerDanVoorraad_GooitInvalidOperationException()
    {
        var item = new VoorraadItem("ART-007", "Lader", 10, 3);

        Assert.Throws<InvalidOperationException>(() => item.GeefUit(11));
        Assert.Equal(10, item.Voorraad);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    public void GeefUit_OngeldigAantal_GooitException(int aantal)
    {
        var item = new VoorraadItem("ART-008", "Headset", 10, 2);

        Assert.Throws<ArgumentOutOfRangeException>(() => item.GeefUit(aantal));
    }

    [Fact]
    public void VoegToe_GeldigAantal_VerhoogtVoorraad()
    {
        var item = new VoorraadItem("ART-009", "Kabel", 2, 5);

        item.VoegToe(10);

        Assert.Equal(12, item.Voorraad);
        Assert.False(item.MoetBesteldWorden);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-5)]
    public void VoegToe_OngeldigAantal_GooitException(int aantal)
    {
        var item = new VoorraadItem("ART-010", "Kabel", 5, 2);

        Assert.Throws<ArgumentOutOfRangeException>(() => item.VoegToe(aantal));
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public void Constructor_LegeCode_GooitException(string? code)
    {
        Assert.Throws<ArgumentException>(() => new VoorraadItem(code!, "Test", 10, 5));
    }

    [Fact]
    public void Constructor_NegatieveVoorraad_GooitException()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => new VoorraadItem("ART-011", "Test", -1, 5));
    }

    [Fact]
    public void Constructor_NegatiefHerbestelpunt_GooitException()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => new VoorraadItem("ART-012", "Test", 10, -1));
    }
}
