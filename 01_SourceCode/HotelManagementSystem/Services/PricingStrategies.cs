using HotelManagementSystem.Interfaces;

namespace HotelManagementSystem.Services;

// Standart fiyat hesaplama: Gecelik ücret x Gece sayısı x (1 - Müşteri indirim oranı)
public class StandardPricingStrategy : IPricingStrategy
{
    public string Name => "Standart Fiyatlandırma";

    public decimal CalculateTotal(decimal nightlyRate, int nights, decimal discountRate)
    {
        decimal rawTotal = nightlyRate * nights;
        return Math.Round(rawTotal * (1m - discountRate), 2);
    }
}

// Open/Closed Prensibi (OCP) örneği: Mevcut kodu bozmadan eklenebilen alternatif strateji
// 5 gece ve üzeri konaklamalarda ekstra %5 uzun konaklama indirimi uygular
public class LongStayPricingStrategy : IPricingStrategy
{
    public string Name => "Uzun Konaklama Fiyatlandırması (5+ Gece %5 Ek İndirim)";

    public decimal CalculateTotal(decimal nightlyRate, int nights, decimal discountRate)
    {
        decimal totalDiscount = nights >= 5 ? discountRate + 0.05m : discountRate;
        decimal rawTotal = nightlyRate * nights;
        return Math.Round(rawTotal * (1m - totalDiscount), 2);
    }
}
