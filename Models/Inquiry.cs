namespace JPTrading.Models;

public class Inquiry
{
    public int Id { get; set; }
    public int UserId { get; set; }
    public string UserName { get; set; } = "";
    public string Subject { get; set; } = "";
    public string Message { get; set; } = "";
    public DateTime CreatedAt { get; set; } = DateTime.Now;
    public string? Reply { get; set; }
    public DateTime? RepliedAt { get; set; }
}