namespace MagazzinoDigitale.Models;

/// <summary>
/// Rappresenta un prodotto presente nel magazzino.
/// </summary>
public sealed class Prodotto
{
    public string Nome { get; private set; }
    public int Quantita { get; private set; }

    public Prodotto(string nome, int quantita)
    {
        if (string.IsNullOrWhiteSpace(nome))
        {
            throw new ArgumentException("Il nome del prodotto non può essere vuoto.", nameof(nome));
        }

        if (quantita < 0)
        {
            throw new ArgumentOutOfRangeException(
                nameof(quantita),
                "La quantità non può essere negativa.");
        }

        Nome = nome.Trim();
        Quantita = quantita;
    }

    /// <summary>
    /// Aggiunge unità alla quantità disponibile.
    /// </summary>
    public void AggiungiQuantita(int quantita)
    {
        if (quantita <= 0)
        {
            throw new ArgumentOutOfRangeException(
                nameof(quantita),
                "La quantità da aggiungere deve essere maggiore di zero.");
        }

        Quantita = checked(Quantita + quantita);
    }

    /// <summary>
    /// Riduce la quantità disponibile. Restituisce false se l'operazione non è valida.
    /// </summary>
    public bool RiduciQuantita(int quantita)
    {
        if (quantita <= 0 || quantita > Quantita)
        {
            return false;
        }

        Quantita -= quantita;
        return true;
    }
}
