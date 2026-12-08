
     namespace JPTrading.Services;

    public static class CurrencyRates
    {
        // Symbol aur "1 USD = kitni units" (demo rates, asli live nahi)
        public static readonly Dictionary<string, (string Symbol, decimal PerUsd)> Rates = new()
        {
            ["USD"] = ("$", 1m),
            ["PKR"] = ("Rs", 280m),
            ["JPY"] = ("¥", 150m),
            ["AED"] = ("AED", 3.67m),
            ["SAR"] = ("SAR", 3.75m),
            ["INR"] = ("₹", 83m),
            ["BDT"] = ("৳", 110m),
            ["CNY"] = ("CN¥", 7.2m),
            ["EUR"] = ("€", 0.92m),
            ["GBP"] = ("£", 0.79m),
            ["CAD"] = ("C$", 1.36m),
            ["AUD"] = ("A$", 1.52m),
            ["KES"] = ("KSh", 130m),
            ["ZAR"] = ("R", 18.5m),
        };

        public static string FromJpy(decimal jpy, string code)
        {
            var usd = jpy / Rates["JPY"].PerUsd;
            var r = Rates[code];
            return $"{r.Symbol} {(usd * r.PerUsd).ToString("N0")}";
        }
    }


