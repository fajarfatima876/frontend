using JPTrading.Models;

namespace JPTrading.Services;

public class ReviewService
{
    private readonly List<Review> _reviews = new();

    public List<Review> GetAll() =>
        _reviews.OrderByDescending(r => r.CreatedAt).ToList();

    public double Average() =>
        _reviews.Count == 0 ? 0 : _reviews.Average(r => r.Rating);

    public void Add(AppUser user, int rating, string comment)
    {
        _reviews.Add(new Review
        {
            Id = _reviews.Count == 0 ? 1 : _reviews.Max(r => r.Id) + 1,
            UserId = user.Id,
            UserName = user.FullName,
            Rating = rating,
            Comment = comment.Trim()
        });
    }
}
