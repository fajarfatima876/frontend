using JPTrading.Models;

namespace JPTrading.Services;

public class BankService
{
    private readonly List<BankAccount> _accounts = new()
    {
        new() { Id = 1, BankName = "Demo Bank Ltd", AccountTitle = "J.P Trading",
                AccountNumber = "0123456789", Iban = "PK00DEMO0000123456789" },
    };

    public List<BankAccount> GetAll() => _accounts;
}
