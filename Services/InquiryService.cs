using JPTrading.Models;

namespace JPTrading.Services;

public class InquiryService
{
    private readonly List<Inquiry> _items = new();
    private readonly NotificationService _notes;

    public InquiryService(NotificationService notes)
    {
        _notes = notes;
    }

    public void Send(AppUser user, string subject, string message)
    {
        _items.Add(new Inquiry
        {
            Id = _items.Count == 0 ? 1 : _items.Max(i => i.Id) + 1,
            UserId = user.Id,
            UserName = user.FullName,
            Subject = subject.Trim(),
            Message = message.Trim()
        });
    }

    public List<Inquiry> GetForUser(int userId) =>
        _items.Where(i => i.UserId == userId).OrderByDescending(i => i.CreatedAt).ToList();

    public List<Inquiry> GetAll() =>
        _items.OrderByDescending(i => i.CreatedAt).ToList();

    public int UnansweredCount => _items.Count(i => i.Reply is null);

    public void Reply(int inquiryId, string reply)
    {
        var item = _items.FirstOrDefault(i => i.Id == inquiryId);
        if (item is null || string.IsNullOrWhiteSpace(reply)) return;

        item.Reply = reply.Trim();
        item.RepliedAt = DateTime.Now;

        _notes.Add(item.UserId, $"Admin replied to your inquiry: \"{item.Subject}\".");
    }
}