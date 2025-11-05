namespace Backend_Exercice1.Models;

public class User
{
    public Guid Id { get; set; }
    public string LastName { get; set; }
    public string FirstName { get; set; }
    public DateTime Birthdate { get; set; }
    public List<BankAccount> Accounts { get; set; } = new();

    public User(string lastName, string firstName, DateTime birthdate)
    {
        Id = Guid.NewGuid();
        LastName = lastName;
        FirstName = firstName;
        Birthdate = birthdate;
    }
}
