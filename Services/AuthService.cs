using JPTrading.Models;

namespace JPTrading.Services;

public class AuthService
{
    private readonly List<AppUser> _users = new()
    {
        // Demo admin account
        new() { Id = 1, FullName = "Admin", Email = "admin@jptrading.com",
                Phone = "", Country = "Japan", Password = "admin123", Role = "Admin" },
    };

    public AppUser? CurrentUser { get; private set; }
    public bool IsLoggedIn => CurrentUser is not null;
    public bool IsAdmin => CurrentUser?.Role == "Admin";

    // Jab login/logout ho to menu ko khabar dene ke liye
    public event Action? OnChange;

    public bool Login(string email, string password)
    {
        var user = _users.FirstOrDefault(u =>
            u.Email.Equals(email, StringComparison.OrdinalIgnoreCase) && u.Password == password);

        // Block kiya hua user login nahi kar sakta
        if (user is null || !user.IsActive) return false;

        CurrentUser = user;
        OnChange?.Invoke();
        return true;
    }

    // Naya buyer banata hai. Agar email pehle se hai to false deta hai.
    public bool Register(AppUser newUser)
    {
        if (_users.Any(u => u.Email.Equals(newUser.Email, StringComparison.OrdinalIgnoreCase)))
            return false;

        newUser.Id = _users.Max(u => u.Id) + 1;
        newUser.Role = "Buyer";
        _users.Add(newUser);

        CurrentUser = newUser; // register ke baad seedha login
        OnChange?.Invoke();
        return true;
    }

    public void Logout()
    {
        CurrentUser = null;
        OnChange?.Invoke();
    }

    public int BuyerCount => _users.Count(u => u.Role == "Buyer");

    public string GetName(int userId) =>
        _users.FirstOrDefault(u => u.Id == userId)?.FullName ?? "Unknown";

    // Users tab ke liye
    public List<AppUser> GetBuyers() =>
        _users.Where(u => u.Role == "Buyer").ToList();

    public void SetActive(int userId, bool active)
    {
        var user = _users.FirstOrDefault(u => u.Id == userId);
        if (user is not null && user.Role == "Buyer")
            user.IsActive = active;
    }
}