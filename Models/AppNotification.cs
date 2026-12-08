namespace JPTrading.Models;

public class AppNotification
{
    public int Id { get; set; }
    public int UserId { get; set; }
    public string Message { get; set; } = "";
    public DateTime CreatedAt { get; set; } = DateTime.Now;
    public bool IsRead { get; set; }
    public string Source { get; set; } = "System"; // System ya Admin
}