using System.Text.Json;
using System.Text.Json.Serialization;
using MagazzinoDigitale.Models;

namespace MagazzinoDigitale.Services;

/// <summary>
/// Salva e carica i prodotti da un file JSON locale.
/// </summary>
public sealed class ArchivioMagazzinoJson
{
    private readonly string _percorsoFile;

    private static readonly JsonSerializerOptions OpzioniJson = new()
    {
        WriteIndented = true,
        PropertyNameCaseInsensitive = true,
        NumberHandling = JsonNumberHandling.Strict
    };

    public ArchivioMagazzinoJson(string percorsoFile)
    {
        if (string.IsNullOrWhiteSpace(percorsoFile))
        {
            throw new ArgumentException("Il percorso del file non può essere vuoto.", nameof(percorsoFile));
        }

        _percorsoFile = Path.GetFullPath(percorsoFile);
    }

    public void Salva(GestioneMagazzino magazzino)
    {
        ArgumentNullException.ThrowIfNull(magazzino);

        string? cartella = Path.GetDirectoryName(_percorsoFile);

        if (!string.IsNullOrEmpty(cartella))
        {
            Directory.CreateDirectory(cartella);
        }

        string percorsoTemporaneo = _percorsoFile + ".tmp";
        string json = JsonSerializer.Serialize(magazzino.OttieniTutti(), OpzioniJson);

        File.WriteAllText(percorsoTemporaneo, json);
        File.Move(percorsoTemporaneo, _percorsoFile, overwrite: true);
    }

    public GestioneMagazzino? Carica()
    {
        if (!File.Exists(_percorsoFile))
        {
            return null;
        }

        string json = File.ReadAllText(_percorsoFile);
        List<Prodotto>? prodotti = JsonSerializer.Deserialize<List<Prodotto>>(json, OpzioniJson);

        if (prodotti is null)
        {
            throw new InvalidDataException("Il file JSON non contiene un elenco di prodotti valido.");
        }

        return new GestioneMagazzino(prodotti);
    }
}
