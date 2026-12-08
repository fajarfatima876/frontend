using JPTrading.Models;

namespace JPTrading.Services;

public class VehicleService
{
    public const decimal JpyToPkr = 1.85m;

    private readonly List<Vehicle> _vehicles = new()
    {
        new() { Id = 1, Make = "Toyota",   Model = "Corolla Axio", Year = 2018, Mileage = 45000, AuctionGrade = "4",   PriceJpy = 1540000, Type = "Car" },
        new() { Id = 2, Make = "Honda",    Model = "Vezel",        Year = 2017, Mileage = 62000, AuctionGrade = "4.5", PriceJpy = 1750000, Type = "Car" },
        new() { Id = 3, Make = "Suzuki",   Model = "Every",        Year = 2016, Mileage = 70000, AuctionGrade = "3.5", PriceJpy = 820000,  Type = "Truck" },
        new() { Id = 4, Make = "Toyota",   Model = "Hiace",        Year = 2015, Mileage = 98000, AuctionGrade = "3.5", PriceJpy = 1900000, Type = "Truck" },
        new() { Id = 5, Make = "Nissan",   Model = "Note",         Year = 2019, Mileage = 30000, AuctionGrade = "4.5", PriceJpy = 1300000, Type = "Car" },
        new() { Id = 6, Make = "Daihatsu", Model = "Hijet",        Year = 2017, Mileage = 55000, AuctionGrade = "4",   PriceJpy = 780000,  Type = "Truck" },
    };

    public List<Vehicle> GetAll() => _vehicles;

    public Vehicle? GetById(int id) => _vehicles.FirstOrDefault(v => v.Id == id);

    public void Add(Vehicle v)
    {
        v.Id = _vehicles.Count == 0 ? 1 : _vehicles.Max(x => x.Id) + 1;
        _vehicles.Add(v);
    }

    public void Update(Vehicle updated)
    {
        var existing = _vehicles.FirstOrDefault(v => v.Id == updated.Id);
        if (existing is null) return;

        existing.Make = updated.Make;
        existing.Model = updated.Model;
        existing.Year = updated.Year;
        existing.Mileage = updated.Mileage;
        existing.AuctionGrade = updated.AuctionGrade;
        existing.PriceJpy = updated.PriceJpy;
        existing.Type = updated.Type;
    }

    public void Delete(int id) => _vehicles.RemoveAll(v => v.Id == id);
}