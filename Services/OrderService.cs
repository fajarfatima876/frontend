using JPTrading.Models;

namespace JPTrading.Services;

public class OrderService
{
    private readonly List<Order> _orders = new();
    private readonly NotificationService _notes;

    public OrderService(NotificationService notes)
    {
        _notes = notes;
    }

    public Order CreateOrder(AppUser user, Vehicle vehicle)
    {
        var order = new Order
        {
            Id = _orders.Count == 0 ? 1001 : _orders.Max(o => o.Id) + 1,
            UserId = user.Id,
            VehicleId = vehicle.Id,
            VehicleName = $"{vehicle.Year} {vehicle.Make} {vehicle.Model}",
            PriceJpy = vehicle.PriceJpy
        };
        _orders.Add(order);

        _notes.Add(user.Id, $"Your purchase request #{order.Id} for {order.VehicleName} has been received.");
        return order;
    }

    public List<Order> GetForUser(int userId) =>
        _orders.Where(o => o.UserId == userId).OrderByDescending(o => o.CreatedAt).ToList();

    public List<Order> GetAll() =>
        _orders.OrderByDescending(o => o.CreatedAt).ToList();

    public void Advance(int orderId)
    {
        var order = _orders.FirstOrDefault(o => o.Id == orderId);
        if (order is null || order.IsDelivered) return;

        order.StatusIndex++;
        NotifyStatus(order);
    }

    public void SetStatus(int orderId, int statusIndex)
    {
        var order = _orders.FirstOrDefault(o => o.Id == orderId);
        if (order is null) return;
        if (statusIndex < 0 || statusIndex >= Order.Stages.Length) return;
        if (order.StatusIndex == statusIndex) return;

        order.StatusIndex = statusIndex;
        NotifyStatus(order);
    }

    private void NotifyStatus(Order order)
    {
        _notes.Add(order.UserId,
            $"Order #{order.Id} ({order.VehicleName}) status changed to: {order.Status}.");
    }
}