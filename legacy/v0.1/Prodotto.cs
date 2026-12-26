class Prodotto
{
    public string Nome { get; private set; }
    public int Quantita { get; private set; }

    public Prodotto(string nome, int quantita)
    {
        if (string.IsNullOrWhiteSpace(nome))
        {
          throw new ArgumentException("Nome non valido");
        }
        Nome = nome;

        if (quantita <= 0)
       {
          throw new ArgumentOutOfRangeException(nameof(quantita), "La quantità deve essere maggiore di zero.");
       }
        Quantita = quantita;
    }
    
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
