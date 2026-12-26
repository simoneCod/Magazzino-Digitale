using MagazzinoDigitale.Models;
using MagazzinoDigitale.Services;
using Xunit;

namespace MagazzinoDigitale.Tests;

public sealed class GestioneMagazzinoTests
{
    [Fact]
    public void AggiungiProdotto_ConNomeValido_AggiungeIlProdotto()
    {
        var magazzino = new GestioneMagazzino();

        bool risultato = magazzino.AggiungiProdotto("Mouse", 5);

        Assert.True(risultato);
        Assert.Equal(5, magazzino.CercaProdotto("mouse")?.Quantita);
    }

    [Fact]
    public void AggiungiProdotto_ConNomeDuplicato_NonAggiungeIlProdotto()
    {
        var magazzino = new GestioneMagazzino();
        magazzino.AggiungiProdotto("Mouse", 5);

        bool risultato = magazzino.AggiungiProdotto("MOUSE", 8);

        Assert.False(risultato);
        Assert.Equal(5, magazzino.CercaProdotto("Mouse")?.Quantita);
        Assert.Equal(1, magazzino.NumeroProdotti);
    }

    [Fact]
    public void RegistraAcquisto_ConQuantitaDisponibile_RiduceLaScorta()
    {
        var magazzino = new GestioneMagazzino();
        magazzino.AggiungiProdotto("Tastiera", 10);

        bool risultato = magazzino.RegistraAcquisto("Tastiera", 3);

        Assert.True(risultato);
        Assert.Equal(7, magazzino.CercaProdotto("Tastiera")?.Quantita);
    }

    [Fact]
    public void RegistraAcquisto_ConQuantitaSuperioreAllaScorta_NonModificaLaScorta()
    {
        var magazzino = new GestioneMagazzino();
        magazzino.AggiungiProdotto("Tastiera", 2);

        bool risultato = magazzino.RegistraAcquisto("Tastiera", 3);

        Assert.False(risultato);
        Assert.Equal(2, magazzino.CercaProdotto("Tastiera")?.Quantita);
    }

    [Fact]
    public void RifornisciProdotto_AumentaLaScorta()
    {
        var magazzino = new GestioneMagazzino();
        magazzino.AggiungiProdotto("Monitor", 2);

        bool risultato = magazzino.RifornisciProdotto("Monitor", 4);

        Assert.True(risultato);
        Assert.Equal(6, magazzino.CercaProdotto("Monitor")?.Quantita);
    }

    [Fact]
    public void RimuoviProdotto_EliminaIlProdotto()
    {
        var magazzino = new GestioneMagazzino();
        magazzino.AggiungiProdotto("Cavo", 3);

        bool risultato = magazzino.RimuoviProdotto("Cavo");

        Assert.True(risultato);
        Assert.Null(magazzino.CercaProdotto("Cavo"));
    }

    [Fact]
    public void Prodotto_NonAccettaQuantitaNegativa()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => new Prodotto("Libro", -1));
    }
}
