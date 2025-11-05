namespace Backend_Exercice1.Models;

public class Bank
{
    public Guid Id { get; set; }
    public string Name { get; set; }
    public List<BankAccount> Accounts { get; set; } = new();
    public List<Transaction> Transactions { get; set; } = new();

    public Bank(string name)
    {
        Id = Guid.NewGuid();
        Name = name;
    }

    public void AddAccount(BankAccount compte)
    {
        compte.BankId = Id;
        compte.Bank = this;
        Accounts.Add(compte);
        Console.WriteLine($"Compte {compte.Iban} ajoute");
    }

    public void ShowAccounts()
    {
        Console.WriteLine($"\n--- Comptes de la banque {Name} ---");
        foreach (var compte in Accounts)
        {
            Console.WriteLine($"IBAN: {compte.Iban} | Proprietaire: {compte.Owner.FirstName} {compte.Owner.LastName} | Solde: {compte.Balance}€");
        }
        Console.WriteLine();
    }
    
    // lister les comptes groupes par owner
    public Dictionary<User, List<BankAccount>> GetAccountsByOwner()
    {
        return Accounts.GroupBy(a => a.Owner)
                       .ToDictionary(g => g.Key, g => g.ToList());
    }

    // lister les comptes ayant plus de X de balance
    public List<BankAccount> GetAccountsWithBalanceOver(decimal minBalance)
    {
        return Accounts.Where(a => a.Balance > minBalance).ToList();
    }

    // donner les X dernieres transactions
    public List<Transaction> GetLastTransactions(int count)
    {
        return Transactions.OrderByDescending(t => t.At).Take(count).ToList();
    }

    // donner le top X des owners les plus riches
    public List<User> GetTopRichestOwners(int count)
    {
        return Accounts
            .GroupBy(a => a.Owner)
            .Select(g => new { Owner = g.Key, TotalBalance = g.Sum(a => a.Balance) })
            .OrderByDescending(x => x.TotalBalance)
            .Take(count)
            .Select(x => x.Owner)
            .ToList();
    }

    // paginer les comptes
    public List<BankAccount> GetAccountsPage(int pageNumber, int pageSize)
    {
        return Accounts.Skip((pageNumber - 1) * pageSize).Take(pageSize).ToList();
    }
}
