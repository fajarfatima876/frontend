namespace JPTrading.Models;

public class AppUser
{
    public int Id { get; set; }
    public string FullName { get; set; } = "";
    public string Email { get; set; } = "";
    public string Phone { get; set; } = "";
    public string Country { get; set; } = "";
    public string Password { get; set; } = "";
    public string Role { get; set; } = "Buyer"; // Buyer ya Admin
    public bool IsActive { get; set; } = true;  // false = admin ne block kiya
}