namespace JPTrading.Models;

public class SheetResult
{
    public string OverallGrade { get; set; } = "";
    public string InteriorGrade { get; set; } = "";
    public string ExteriorGrade { get; set; } = "";
    public string Mileage { get; set; } = "";
    public List<SheetRemark> Remarks { get; set; } = new();
}

public class SheetRemark
{
    public string Japanese { get; set; } = "";
    public string English { get; set; } = "";
    public string Urdu { get; set; } = "";
}
