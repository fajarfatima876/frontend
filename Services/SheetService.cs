using JPTrading.Models;

namespace JPTrading.Services;

public class SheetService
{
    // Abhi nakli translation. Baad mein asli OCR + glossary yahan aayegi.
    public async Task<SheetResult> TranslateAsync(string fileName)
    {
        await Task.Delay(1500); // jaise OCR chal raha ho

        return new SheetResult
        {
            OverallGrade = "4",
            InteriorGrade = "B",
            ExteriorGrade = "A",
            Mileage = "45,000 km (genuine)",
            Remarks = new()
            {
                new() { Japanese = "小キズ", English = "Small scratches", Urdu = "چھوٹے خراش" },
                new() { Japanese = "凹み", English = "Dent", Urdu = "ڈینٹ / دبا ہوا حصہ" },
                new() { Japanese = "塗装", English = "Repainted panel", Urdu = "دوبارہ پینٹ کیا گیا پینل" },
                new() { Japanese = "錆", English = "Rust", Urdu = "زنگ" },
                new() { Japanese = "修復歴なし", English = "No accident repair history", Urdu = "حادثے کی مرمت کی کوئی تاریخ نہیں" },
            }
        };
    }
}
