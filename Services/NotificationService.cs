using JPTrading.Models;

namespace JPTrading.Services;

public class NotificationService
{
    private readonly List<AppNotification> _items = new();

    // Menu ko khabar dene ke liye (unread badge)
    public event Action? OnChange;

    public void Add(int userId, string message, string source = "System")
    {
        _items.Add(new AppNotification
        {
            Id = _items.Count == 0 ? 1 : _items.Max(n => n.Id) + 1,
            UserId = userId,
            Message = message,
            Source = source
        });
        OnChange?.Invoke();
    }

    public List<AppNotification> GetForUser(int userId) =>
        _items.Where(n => n.UserId == userId).OrderByDescending(n => n.CreatedAt).ToList();

    // Admin ki history ke liye: saari notifications
    public List<AppNotification> GetAll() =>
        _items.OrderByDescending(n => n.CreatedAt).ToList();

    public int UnreadCount(int userId) =>
        _items.Count(n => n.UserId == userId && !n.IsRead);

    public void MarkAllRead(int userId)
    {
        foreach (var n in _items.Where(n => n.UserId == userId))
            n.IsRead = true;
        OnChange?.Invoke();
    }
}