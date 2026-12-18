namespace HotelManagementSystem.Interfaces;

// Open/Closed Prensibi (OCP):
// Yeni ücretlendirme stratejisi eklemek için mevcut servis kodu değiştirilmez,
// sadece bu arayüzü uygulayan yeni bir sınıf eklenir.
public interface IPricingStrategy
{
    string Name { get; }
    decimal CalculateTotal(decimal nightlyRate, int nights, decimal discountRate);
}
