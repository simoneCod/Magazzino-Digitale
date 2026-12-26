/*
   VARIABILI
*/
string inputNomeProdotto = "";


/*
   DIZIONARIO
*/
Dictionary<string, Prodotto> magazzino = new Dictionary<string, Prodotto>(StringComparer.OrdinalIgnoreCase);

magazzino.Add("Shampoo", new Prodotto("Shampoo", 10));
magazzino.Add("Cover", new Prodotto("Cover", 4));
magazzino.Add("Sapone", new Prodotto("Sapone", 55));

/*
   METODI
*/


//Metodo stampa lista 2
void StampaLista(){

Console.WriteLine("\nProdotti presenti nel magazzino: ");
foreach (var prodotto in magazzino)
{
    Console.WriteLine($"{prodotto.Value.Nome}: {prodotto.Value.Quantita}");

}
Console.WriteLine("");

}

//Metodo aggiorna magazino dopo un acquisto 
bool AggiornaMagazzino(string nomeProdotto, int quantitaAcquistata)
{

  if( !(magazzino.ContainsKey(nomeProdotto)) )
  {
    Console.WriteLine("Il prodotto non é presente in magazzino!");
    return false;

  }
  else if(quantitaAcquistata <= 0)
  {
    Console.WriteLine("Devi acquistare almeno un prodotto!");
    return false;
  }

  else if(quantitaAcquistata > magazzino [nomeProdotto].Quantita)
  {
    Console.WriteLine($"La quantitá che desideri acquistare supera la quantitá disponibile: {magazzino[nomeProdotto].Quantita}");
    return false;
  }
  else
  {
    Console.WriteLine($"\nQuantitá presente prima dell'acquisto del prodotto:{magazzino[nomeProdotto].Quantita}");

    if (magazzino[nomeProdotto].RiduciQuantita(quantitaAcquistata))
   {
      
      Console.WriteLine($"Quantitá aggiornata presente del prodotto:{magazzino[nomeProdotto].Quantita}");
      return true;
   }
   else
   {
      Console.WriteLine("Errore! L'acquisto é fallito.");
      return false;
   }
  
  }

  
  
}



//Metodo di acquisto di un prodotto 1
void RicercaEAcquistoProdotto()
{

Console.WriteLine("==Cerca un prodotto e acquista== ");

Console.Write("Nome prodotto: ");
string input1 = Console.ReadLine();

Console.Write("Quantitá da acquistare: ");
string input2 = Console.ReadLine();

inputNomeProdotto = input1.Trim();
if(!string.IsNullOrWhiteSpace(inputNomeProdotto)){
  if(int.TryParse(input2.Trim(), out int inputQuantitaProdotto))
  { 

   if(AggiornaMagazzino(inputNomeProdotto, inputQuantitaProdotto))
   {
     StampaLista();
   }
  
  }

  else 
  {
    Console.WriteLine("Invalido! Inserisci un numero con questo formato (1 - 10 - 100).");
  } 

}
  else
  {
    Console.WriteLine("Errore! Inserisci il nome di un prodotto.");
  }
}

//Metodo di inserimento di nuovi prodotti
void AggiungiProdottiMagazzino()
{
  Console.WriteLine("==Inserisci un nuovo prodotto nel magazzino== ");
  Console.Write("Nome prodotto: ");
  string input1 = Console.ReadLine();

  Console.Write("Quantitá del prodotto: ");
  string input2 = Console.ReadLine();

  string nomeProdotto = input1.Trim();

  if(string.IsNullOrWhiteSpace(nomeProdotto))
  {
    Console.WriteLine("Errore! Inserire il nome del prodotto.");
    return;
    
  }

  if (magazzino.ContainsKey(nomeProdotto))
  {
    Console.WriteLine("Errore! Il prodotto é giá esistente.");
    return;  
  }
    
  if(!int.TryParse(input2.Trim(), out int quantitaProdotto) || quantitaProdotto <= 0 )
  { 
    Console.WriteLine("Errore! Inserire il numero con formato cifre (1,2,3...) o una quantitá maggiore di 0.");
    return;
  }
  
  magazzino.Add(nomeProdotto, new Prodotto(nomeProdotto,quantitaProdotto));
  Console.WriteLine($"Il prodotto: {nomeProdotto} | {magazzino[nomeProdotto].Nome}, é stato inserito correttamente");
 
}

//Metodo di inizio programma menú
void ProgammaMagazzino()
{
  bool attivo = true;

  Console.WriteLine("\nBevenuto nel Magazzino digitale di Simone Serio (v0.1)!");
  while(attivo)
  {
   
   Console.WriteLine("\nScelte disponibili:");
   Console.WriteLine("- 1(Acquista un prodotto)");
   Console.WriteLine("- 2(Stampa la lista dei prodotti disponibili in magazzino)");
   Console.WriteLine("- 3(Aggiungi un prodotto nel magazzino)");
   Console.WriteLine("- x(Terminare il programma)");
   Console.Write("\nInserisci: ");
   string input = Console.ReadLine();
   string scelta = input.Trim().ToLower(); //aggiunto qui to lower per la scelta x visto che in maiuscola non funzionerebbe
    switch(scelta)
    {
      
      case "1":
       RicercaEAcquistoProdotto();
       attivo = true;
      break;

      case "2":
       StampaLista();
       attivo = true;
      break;

      case "3":
       AggiungiProdottiMagazzino();
       attivo = true;
      break;
      
      case "x":
      Console.WriteLine("Programma terminato.");
      attivo = false;
      break;


      default:
        Console.WriteLine("Errore, Inserisci un numero intero ex(1 - 10 -100) o seleziona correttamente una dell scelte possibili!");
        attivo = true;
      break;

      
    }

    

  }



}


/*
   MAIN 
*/

ProgammaMagazzino();
