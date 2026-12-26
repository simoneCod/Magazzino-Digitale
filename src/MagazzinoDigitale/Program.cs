using System.Globalization;
using MagazzinoDigitale.Services;

namespace MagazzinoDigitale;

internal static class Program
{
    private static readonly string PercorsoDati = Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
        "MagazzinoDigitale",
        "magazzino.json");

    private static void Main()
    {
        ArchivioMagazzinoJson archivio = new(PercorsoDati);
        GestioneMagazzino magazzino;

        try
        {
            magazzino = archivio.Carica() ?? GestioneMagazzino.CreaMagazzinoIniziale();
            archivio.Salva(magazzino);
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or System.Text.Json.JsonException or ArgumentException)
        {
            Console.WriteLine($"Non è stato possibile caricare i dati: {ex.Message}");
            Console.WriteLine("Verrà avviato un magazzino iniziale. I dati esistenti non vengono cancellati automaticamente.");
            magazzino = GestioneMagazzino.CreaMagazzinoIniziale();
        }

        bool inEsecuzione = true;

        while (inEsecuzione)
        {
            Console.WriteLine();
            Console.WriteLine("==================================");
            Console.WriteLine("       MAGAZZINO DIGITALE");
            Console.WriteLine("==================================");
            Console.WriteLine("1 - Visualizza prodotti");
            Console.WriteLine("2 - Cerca un prodotto");
            Console.WriteLine("3 - Aggiungi un prodotto");
            Console.WriteLine("4 - Registra un acquisto");
            Console.WriteLine("5 - Rifornisci un prodotto");
            Console.WriteLine("6 - Rimuovi un prodotto");
            Console.WriteLine("X - Esci");
            Console.Write("Scelta: ");

            string scelta = Console.ReadLine()?.Trim().ToLowerInvariant() ?? string.Empty;

            switch (scelta)
            {
                case "1":
                    StampaProdotti(magazzino);
                    break;
                case "2":
                    CercaProdotto(magazzino);
                    break;
                case "3":
                    AggiungiProdotto(magazzino);
                    SalvaDati(archivio, magazzino);
                    break;
                case "4":
                    RegistraAcquisto(magazzino);
                    SalvaDati(archivio, magazzino);
                    break;
                case "5":
                    RifornisciProdotto(magazzino);
                    SalvaDati(archivio, magazzino);
                    break;
                case "6":
                    RimuoviProdotto(magazzino);
                    SalvaDati(archivio, magazzino);
                    break;
                case "x":
                    inEsecuzione = false;
                    Console.WriteLine("Programma terminato.");
                    break;
                default:
                    Console.WriteLine("Scelta non valida. Inserisci 1, 2, 3, 4, 5, 6 oppure X.");
                    break;
            }
        }
    }

    private static void StampaProdotti(GestioneMagazzino magazzino)
    {
        Console.WriteLine();
        Console.WriteLine("PRODOTTI IN MAGAZZINO");

        if (magazzino.NumeroProdotti == 0)
        {
            Console.WriteLine("Il magazzino è vuoto.");
            return;
        }

        foreach (var prodotto in magazzino.OttieniTutti())
        {
            Console.WriteLine($"- {prodotto.Nome}: {prodotto.Quantita}");
        }
    }

    private static void CercaProdotto(GestioneMagazzino magazzino)
    {
        string nome = LeggiTesto("Nome prodotto: ");
        var prodotto = magazzino.CercaProdotto(nome);

        Console.WriteLine(prodotto is null
            ? "Prodotto non trovato."
            : $"Trovato: {prodotto.Nome} | Quantità: {prodotto.Quantita}");
    }

    private static void AggiungiProdotto(GestioneMagazzino magazzino)
    {
        string nome = LeggiTesto("Nome nuovo prodotto: ");
        int quantita = LeggiIntero("Quantità iniziale (0 o più): ", 0);

        Console.WriteLine(magazzino.AggiungiProdotto(nome, quantita)
            ? "Prodotto aggiunto correttamente."
            : "Operazione non riuscita: nome non valido o prodotto già esistente.");
    }

    private static void RegistraAcquisto(GestioneMagazzino magazzino)
    {
        string nome = LeggiTesto("Prodotto acquistato: ");
        int quantita = LeggiIntero("Quantità acquistata: ", 1);

        Console.WriteLine(magazzino.RegistraAcquisto(nome, quantita)
            ? "Acquisto registrato. Quantità aggiornata."
            : "Acquisto non riuscito: prodotto assente o quantità non disponibile.");
    }

    private static void RifornisciProdotto(GestioneMagazzino magazzino)
    {
        string nome = LeggiTesto("Prodotto da rifornire: ");
        int quantita = LeggiIntero("Quantità da aggiungere: ", 1);

        Console.WriteLine(magazzino.RifornisciProdotto(nome, quantita)
            ? "Rifornimento registrato."
            : "Rifornimento non riuscito: prodotto non trovato.");
    }

    private static void RimuoviProdotto(GestioneMagazzino magazzino)
    {
        string nome = LeggiTesto("Prodotto da rimuovere: ");

        Console.WriteLine(magazzino.RimuoviProdotto(nome)
            ? "Prodotto rimosso."
            : "Prodotto non trovato.");
    }

    private static string LeggiTesto(string messaggio)
    {
        while (true)
        {
            Console.Write(messaggio);
            string? valore = Console.ReadLine();

            if (!string.IsNullOrWhiteSpace(valore))
            {
                return valore.Trim();
            }

            Console.WriteLine("Il valore non può essere vuoto.");
        }
    }

    private static int LeggiIntero(string messaggio, int minimo)
    {
        while (true)
        {
            Console.Write(messaggio);
            string? input = Console.ReadLine();

            if (int.TryParse(input, NumberStyles.Integer, CultureInfo.InvariantCulture, out int valore)
                && valore >= minimo)
            {
                return valore;
            }

            Console.WriteLine($"Inserisci un numero intero maggiore o uguale a {minimo}.");
        }
    }

    private static void SalvaDati(ArchivioMagazzinoJson archivio, GestioneMagazzino magazzino)
    {
        try
        {
            archivio.Salva(magazzino);
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            Console.WriteLine($"Attenzione: impossibile salvare i dati. {ex.Message}");
        }
    }
}
