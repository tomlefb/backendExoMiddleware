namespace Backend_Exercice1.Models;

public class Transaction
{
    public Guid Id { get; set; }
    public Guid AccountId { get; set; }
    public DateTime At { get; set; }
    public string Kind { get; set; }
    public decimal Amount { get; set; }

    public Transaction(Guid accountId, string kind, decimal amount)
    {
        Id = Guid.NewGuid();
        AccountId = accountId;
        At = DateTime.Now;
        Kind = kind;
        Amount = amount;
    }
}