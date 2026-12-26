# Magazzino Digitale

Applicazione console in C#/.NET per gestire un piccolo magazzino: prodotti, quantità, acquisti e salvataggio dei dati in JSON.

Il progetto nasce dal programma **Magazzino digitale v0.1** e ne conserva il codice originale in `legacy/v0.1`. La versione attuale introduce una struttura più ordinata, separando modello, logica applicativa, persistenza e interfaccia.

## Funzionalità

- Visualizzare tutti i prodotti presenti.
- Cercare un prodotto senza distinzione tra maiuscole e minuscole.
- Aggiungere un prodotto, evitando nomi vuoti o duplicati.
- Registrare un acquisto, impedendo quantità non valide o superiori alla disponibilità.
- Rimuovere un prodotto.
- Salvare automaticamente il magazzino in un file JSON.
- Ricaricare i dati all'avvio.
- Eseguire test automatici sulla logica del magazzino.

## Requisiti

- .NET 8 SDK o successivo compatibile con .NET 8.

## Avvio

Dalla cartella principale del repository:

```bash
dotnet run --project src/MagazzinoDigitale
```

Al primo avvio viene creato un magazzino iniziale con Shampoo, Cover e Sapone. I dati vengono salvati in `magazzino.json` nella cartella dati dell'applicazione.

## Test

```bash
dotnet test
```

## Struttura

```text
src/
  MagazzinoDigitale/
    Models/Prodotto.cs
    Services/GestioneMagazzino.cs
    Services/ArchivioMagazzinoJson.cs
    Program.cs
tests/
  MagazzinoDigitale.Tests/
legacy/
  v0.1/
    Program.cs
    Prodotto.cs
```

## Concetti C# utilizzati

Classi e oggetti, proprietà con setter privato, costruttori, dizionari, metodi con valori di ritorno, LINQ, eccezioni, nullable reference types, serializzazione JSON e test unitari.

## Evoluzione

- **v0.1** – versione originale monolitica, conservata senza modifiche in `legacy/v0.1`.
- **v1.0** – separazione delle responsabilità, validazione centralizzata, persistenza JSON e test automatici.

## Nota

Questo è un progetto didattico in evoluzione. La persistenza JSON è pensata per un'applicazione locale e non per accessi concorrenti o utilizzo multiutente.
