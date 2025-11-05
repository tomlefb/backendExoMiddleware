namespace Backend_Exercice1.Models;

public class BankAccount
{
    public Guid Id { get; set; }
    public Guid OwnerId { get; set; }
    public User Owner { get; set; }
    public string Iban { get; set; }
    public decimal Balance { get; set; }
    public Guid? BankId { get; set; }
    public Bank? Bank { get; set; }

    public BankAccount(User owner, string iban, decimal balanceInitial = 0)
    {
        Id = Guid.NewGuid();
        OwnerId = owner.Id;
        Owner = owner;
        Iban = iban;
        Balance = balanceInitial;
        owner.Accounts.Add(this);
    }
    
    public void Deposit(decimal amount)
    {
        if (amount <= 0)
        {
            Console.WriteLine("Le montant doit etre positif");
            return;
        }

        Balance += amount;

        // ajouter transaction a la banque
        if (Bank != null)
        {
            Bank.Transactions.Add(new Transaction(Id, "Deposit", amount));
        }

        Console.WriteLine($"Depot de {amount}€ effectue. Nouveau solde: {Balance}€");
    }

    public void Withdraw(decimal amount)
    {
        if (amount <= 0)
        {
            Console.WriteLine("Le montant doit etre positif");
            return;
        }

        if (Balance < amount)
        {
            Console.WriteLine("Solde insuffisant");
            return;
        }

        Balance -= amount;

        // ajouter transaction a la banque
        if (Bank != null)
        {
            Bank.Transactions.Add(new Transaction(Id, "Withdraw", amount));
        }

        Console.WriteLine($"Retrait de {amount}€ effectue. Nouveau solde: {Balance}€");
    }

    // transferer de l'argent vers un autre compte
    public void Transfer(BankAccount recipient, decimal amount)
    {
        if (amount <= 0)
        {
            Console.WriteLine("Le montant doit etre positif");
            return;
        }

        if (Balance < amount)
        {
            Console.WriteLine("Solde insuffisant pour le transfert");
            return;
        }
        
        this.Withdraw(amount);
        recipient.Deposit(amount);

        Console.WriteLine($"Transfert de {amount}€ vers {recipient.Owner.FirstName} {recipient.Owner.LastName} effectue");
    }
}
