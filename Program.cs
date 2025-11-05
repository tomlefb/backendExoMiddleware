using Backend_Exercice1.Models;
using System.Net;
using System.Text;
using System.Text.Json;

namespace Backend_Exercice1;

class Program
{
    static Bank bank = new Bank("MaBanque");
    static List<User> users = new List<User>();

    static void Main(string[] args)
    {
        // creer un HttpListener
        var listener = new HttpListener();
        listener.Prefixes.Add("http://localhost:5000/");
        listener.Start();

        Console.WriteLine("Serveur HTTP demarre sur http://localhost:5000");
        Console.WriteLine("Endpoints disponibles:");
        Console.WriteLine("  POST /users");
        Console.WriteLine("  POST /accounts");
        Console.WriteLine("  POST /accounts/{id}/deposit");
        Console.WriteLine("  POST /accounts/{id}/withdraw");
        Console.WriteLine("  GET  /accounts");
        Console.WriteLine("\nAppuyez sur Ctrl+C pour arreter\n");

        // boucle infinie pour ecouter les requetes
        while (true)
        {
            try
            {
                // attendre une requete
                var context = listener.GetContext();
                var request = context.Request;
                var response = context.Response;

                Console.WriteLine($"{request.HttpMethod} {request.Url?.AbsolutePath}");

                // router la requete
                HandleRequest(request, response);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Erreur: {ex.Message}");
            }
        }
    }

    static Dictionary<string, Action<HttpListenerRequest, HttpListenerResponse>> routes = new()
    {
        ["GET /"] = (req, res) => SendResponse(res, 200, "API Bancaire - Port 5000"),
        ["POST /users"] = CreateUser,
        ["POST /accounts"] = CreateAccount,
        ["GET /accounts"] = GetAccounts,
    };

    static void HandleRequest(HttpListenerRequest request, HttpListenerResponse response)
    {
        var method = request.HttpMethod;
        var path = request.Url?.AbsolutePath ?? "";
        var routeKey = $"{method} {path}";

        try
        {
            // verifier si c'est une route exacte
            if (routes.ContainsKey(routeKey))
            {
                routes[routeKey](request, response);
            }
            // routes dynamiques (avec ID dans l'URL)
            else if (method == "POST" && path.StartsWith("/accounts/") && path.EndsWith("/deposit"))
            {
                Deposit(request, response);
            }
            else if (method == "POST" && path.StartsWith("/accounts/") && path.EndsWith("/withdraw"))
            {
                Withdraw(request, response);
            }
            else
            {
                SendResponse(response, 404, new { error = "Route non trouvee" });
            }
        }
        catch (Exception ex)
        {
            SendResponse(response, 500, new { error = ex.Message });
        }
    }

    static void CreateUser(HttpListenerRequest request, HttpListenerResponse response)
    {
        // lire le body JSON
        var body = ReadBody(request);
        var options = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
        var data = JsonSerializer.Deserialize<CreateUserData>(body, options);

        if (data == null || string.IsNullOrEmpty(data.LastName) || string.IsNullOrEmpty(data.FirstName))
        {
            SendResponse(response, 400, new { error = "Donnees invalides" });
            return;
        }
        
        var user = new User(data.LastName, data.FirstName, data.Birthdate);
        users.Add(user);

        SendResponse(response, 201, user);
    }

    static void CreateAccount(HttpListenerRequest request, HttpListenerResponse response)
    {
        var body = ReadBody(request);
        var options = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
        var data = JsonSerializer.Deserialize<CreateAccountData>(body, options);

        if (data == null)
        {
            SendResponse(response, 400, new { error = "Donnees invalides" });
            return;
        }

        var owner = users.FirstOrDefault(u => u.Id == data.OwnerId);
        if (owner == null)
        {
            SendResponse(response, 400, new { error = "Utilisateur non trouve" });
            return;
        }

        var account = new BankAccount(owner, data.Iban, data.BalanceInitial);
        bank.AddAccount(account);

        SendResponse(response, 201, new
        {
            account.Id,
            account.Iban,
            account.Balance,
            Owner = new { owner.Id, owner.FirstName, owner.LastName }
        });
    }

    static void Deposit(HttpListenerRequest request, HttpListenerResponse response)
    {
        // extraire l'ID depuis l'URL
        var parts = request.Url?.AbsolutePath.Split('/');
        if (parts == null || parts.Length < 3 || !Guid.TryParse(parts[2], out var accountId))
        {
            SendResponse(response, 400, new { error = "ID invalide" });
            return;
        }

        var body = ReadBody(request);
        var options = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
        var data = JsonSerializer.Deserialize<AmountData>(body, options);

        if (data == null)
        {
            SendResponse(response, 400, new { error = "Donnees invalides" });
            return;
        }

        var account = bank.Accounts.FirstOrDefault(a => a.Id == accountId);
        if (account == null)
        {
            SendResponse(response, 404, new { error = "Compte non trouve" });
            return;
        }

        try
        {
            account.Deposit(data.Amount);
            SendResponse(response, 200, new
            {
                message = $"Depot de {data.Amount}€ effectue",
                newBalance = account.Balance
            });
        }
        catch (Exception ex)
        {
            SendResponse(response, 400, new { error = ex.Message });
        }
    }

    static void Withdraw(HttpListenerRequest request, HttpListenerResponse response)
    {
        // extraire l'ID depuis l'URL
        var parts = request.Url?.AbsolutePath.Split('/');
        if (parts == null || parts.Length < 3 || !Guid.TryParse(parts[2], out var accountId))
        {
            SendResponse(response, 400, new { error = "ID invalide" });
            return;
        }

        var body = ReadBody(request);
        var options = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
        var data = JsonSerializer.Deserialize<AmountData>(body, options);

        if (data == null)
        {
            SendResponse(response, 400, new { error = "Donnees invalides" });
            return;
        }

        var account = bank.Accounts.FirstOrDefault(a => a.Id == accountId);
        if (account == null)
        {
            SendResponse(response, 404, new { error = "Compte non trouve" });
            return;
        }

        try
        {
            account.Withdraw(data.Amount);
            SendResponse(response, 200, new
            {
                message = $"Retrait de {data.Amount}€ effectue",
                newBalance = account.Balance
            });
        }
        catch (Exception ex)
        {
            SendResponse(response, 400, new { error = ex.Message });
        }
    }

    static void GetAccounts(HttpListenerRequest request, HttpListenerResponse response)
    {
        var accounts = bank.Accounts.Select(a => new
        {
            a.Id,
            a.Iban,
            a.Balance,
            Owner = new { a.Owner.Id, a.Owner.FirstName, a.Owner.LastName }
        }).ToList();

        SendResponse(response, 200, accounts);
    }

    // utilitaires

    static string ReadBody(HttpListenerRequest request)
    {
        using var reader = new StreamReader(request.InputStream, request.ContentEncoding);
        return reader.ReadToEnd();
    }

    static void SendResponse(HttpListenerResponse response, int statusCode, object data)
    {
        response.StatusCode = statusCode;
        response.ContentType = "application/json";

        string json;
        if (data is string str)
        {
            json = JsonSerializer.Serialize(new { message = str });
        }
        else
        {
            json = JsonSerializer.Serialize(data);
        }

        var buffer = Encoding.UTF8.GetBytes(json);
        response.ContentLength64 = buffer.Length;
        response.OutputStream.Write(buffer, 0, buffer.Length);
        response.OutputStream.Close();
    }
}

// DTOs
class CreateUserData
{
    public string LastName { get; set; } = "";
    public string FirstName { get; set; } = "";
    public DateTime Birthdate { get; set; }
}

class CreateAccountData
{
    public Guid OwnerId { get; set; }
    public string Iban { get; set; } = "";
    public decimal BalanceInitial { get; set; }
}

class AmountData
{
    public decimal Amount { get; set; }
}
