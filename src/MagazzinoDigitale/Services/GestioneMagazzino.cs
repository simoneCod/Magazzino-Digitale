using MagazzinoDigitale.Models;

namespace MagazzinoDigitale.Services;

/// <summary>
/// Contiene le operazioni e le regole di gestione del magazzino.
/// </summary>
public sealed class GestioneMagazzino
{
    private readonly Dictionary<string, Prodotto> _prodotti =
        new(StringComparer.OrdinalIgnoreCase);

    public int NumeroProdotti => _prodotti.Count;

    public GestioneMagazzino()
    {
    }

    public GestioneMagazzino(IEnumerable<Prodotto> prodotti)
    {
        ArgumentNullException.ThrowIfNull(prodotti);

        foreach (Prodotto prodotto in prodotti)
        {
            AggiungiProdotto(prodotto.Nome, prodotto.Quantita);
        }
    }

    public IReadOnlyCollection<Prodotto> OttieniTutti()
    {
        return _prodotti.Values
            .OrderBy(prodotto => prodotto.Nome, StringComparer.OrdinalIgnoreCase)
            .ToArray();
    }

    public Prodotto? CercaProdotto(string nome)
    {
        if (string.IsNullOrWhiteSpace(nome))
        {
            return null;
        }

        _prodotti.TryGetValue(nome.Trim(), out Prodotto? prodotto);
        return prodotto;
    }

    public bool AggiungiProdotto(string nome, int quantita)
    {
        if (string.IsNullOrWhiteSpace(nome) || quantita < 0)
        {
            return false;
        }

        string nomePulito = nome.Trim();

        if (_prodotti.ContainsKey(nomePulito))
        {
            return false;
        }

        _prodotti.Add(nomePulito, new Prodotto(nomePulito, quantita));
        return true;
    }

    public bool RegistraAcquisto(string nome, int quantita)
    {
        Prodotto? prodotto = CercaProdotto(nome);
        return prodotto is not null && prodotto.RiduciQuantita(quantita);
    }

    public bool RifornisciProdotto(string nome, int quantita)
    {
        Prodotto? prodotto = CercaProdotto(nome);

        if (prodotto is null || quantita <= 0)
        {
            return false;
        }

        prodotto.AggiungiQuantita(quantita);
        return true;
    }

    public bool RimuoviProdotto(string nome)
    {
        return !string.IsNullOrWhiteSpace(nome) && _prodotti.Remove(nome.Trim());
    }

    public static GestioneMagazzino CreaMagazzinoIniziale()
    {
        return new GestioneMagazzino(new[]
        {
            new Prodotto("Shampoo", 10),
            new Prodotto("Cover", 4),
            new Prodotto("Sapone", 55)
        });
    }
}
