namespace JPTrading.Models;

public class BankAccount
{
    public int Id { get; set; }
    public string BankName { get; set; } = "";
    public string AccountTitle { get; set; } = "";
    public string AccountNumber { get; set; } = "";
    public string Iban { get; set; } = "";
}